using Xunit;

namespace BusinessSquare.IntegrationTests.EdgeCases;

public class OwnershipPeriodTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private async Task<(Guid Property, Func<decimal, string, string?, Guid?, Task<ApiResult>> Assign)> NewAsync()
    {
        var company = await api.NewCompanyAsync();
        var property = await api.NewPropertyAsync(company);
        return (property, async (share, from, to, owner) => await api.Admin.PostAsync($"properties/{property}/ownerships",
            new { ownerId = owner ?? await api.NewOwnerAsync(company), sharePercentage = share, effectiveFrom = from, effectiveTo = to }));
    }

    [Fact]
    public async Task A_property_changes_hands_without_a_gap_or_an_overlap()
    {
        var (property, assign) = await NewAsync();
        var seller = (await assign(100, "2026-01-01", null, null)).Data.GetGuid();
        Assert.Equal("ownership.exceeds_100", (await assign(100, "2026-07-01", null, null)).Code);

        var version = (await api.Admin.GetAsync($"properties/{property}/ownerships")).Data[0].GetProperty("version").GetUInt32();
        Assert.Equal(200, (await api.Admin.PostAsync($"properties/{property}/ownerships/{seller}/end", new { lastDay = "2026-06-30", version })).Status);
        Assert.Equal("ownership.exceeds_100", (await assign(1, "2026-06-30", null, null)).Code);
        Assert.Equal(201, (await assign(100, "2026-07-01", null, null)).Status);
    }

    [Fact]
    public async Task Three_equal_owners_leave_a_ten_thousandth_that_can_still_be_assigned()
    {
        var (_, assign) = await NewAsync();
        for (var i = 0; i < 3; i++) Assert.Equal(201, (await assign(33.3333m, "2026-01-01", null, null)).Status);
        var refused = await assign(0.0002m, "2026-01-01", null, null);
        Assert.Equal("ownership.exceeds_100", refused.Code);
        Assert.Contains("0.0001", refused.Message);
        Assert.Equal(201, (await assign(0.0001m, "2026-01-01", null, null)).Status);
    }

    [Theory]
    [InlineData("2026-03-01", "2026-03-01", 201)] // a single day
    [InlineData("2028-02-29", null, 201)] // a leap day
    [InlineData("2027-02-29", null, 400)] // not a day at all
    [InlineData("2026-03-02", "2026-03-01", 422)]
    [InlineData("0001-01-01", null, 422)]
    [InlineData("1950-01-01", "9999-12-31", 201)]
    [InlineData("01/03/2026", null, 400)]
    [InlineData("2026-03-01T00:00:00Z", null, 400)]
    public async Task Dates(string from, string? to, int status) => Assert.Equal(status, (await (await NewAsync()).Assign(10, from, to, null)).Status);

    [Fact]
    public async Task An_owner_may_come_back_but_not_hold_two_shares_on_one_day()
    {
        var company = await api.NewCompanyAsync();
        var (property, owner) = (await api.NewPropertyAsync(company), await api.NewOwnerAsync(company));
        Task<ApiResult> Assign(string from, string? to) =>
            api.Admin.PostAsync($"properties/{property}/ownerships", new { ownerId = owner, sharePercentage = 10, effectiveFrom = from, effectiveTo = to });
        Assert.Equal(201, (await Assign("2026-01-01", "2026-03-31")).Status);
        Assert.Equal("ownership.owner_already_assigned", (await Assign("2026-03-31", null)).Code);
        Assert.Equal(201, (await Assign("2026-04-01", null)).Status);
    }

    [Fact]
    public async Task An_ended_ownership_cannot_be_ended_later_or_before_it_began()
    {
        var (property, assign) = await NewAsync();
        var id = (await assign(10, "2026-02-01", "2026-05-31", null)).Data.GetGuid();
        async Task<string?> End(string lastDay)
        {
            var version = (await api.Admin.GetAsync($"properties/{property}/ownerships")).Data[0].GetProperty("version").GetUInt32();
            return (await api.Admin.PostAsync($"properties/{property}/ownerships/{id}/end", new { lastDay, version })).Code;
        }
        Assert.Equal("ownership.invalid_period", await End("2026-06-01"));
        Assert.Equal("ownership.invalid_period", await End("2026-01-31"));
        Assert.Null(await End("2026-02-01"));
    }
}
