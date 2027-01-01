using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Who takes a request that names no unit, and so no branch. Needs a database of its own, because it starts without any company.</summary>
public class SpaceRequestCompanyTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task The_first_active_company_takes_it_and_without_one_the_visitor_is_told()
    {
        var refused = await api.Anonymous().PostAsync("public/space-requests", ApiFactory.SpaceRequest(api.NewPhone()));
        Assert.Equal((422, "lead.no_company_to_take_it"), (refused.Status, refused.Code));

        var first = await api.NewCompanyAsync();
        await api.NewBranchAsync(first);
        var second = await api.NewCompanyAsync();
        Assert.Equal(first, await TakerAsync());

        var version = (await api.Admin.GetAsync($"organizations/{first}")).Version;
        Assert.Equal(200, (await api.Admin.PutAsync($"organizations/{first}", new { nameAr = "شركة", nameEn = "Company", isActive = false, version })).Status);
        Assert.Equal(second, await TakerAsync());
    }

    private async Task<Guid> TakerAsync() =>
        await api.ScalarAsync<Guid>($"SELECT \"OrganizationId\" FROM leasing.\"Leads\" WHERE \"Id\" = '{await api.NewSpaceRequestAsync()}'");
}
