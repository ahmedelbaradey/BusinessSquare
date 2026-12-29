using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Agreements for a building, a floor or a single unit instead of a whole property.</summary>
public class AgreementCoverageTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Tells_which_part_is_covered()
    {
        var company = await api.NewCompanyAsync();
        var (property, building, floor) = await api.NewFloorAsync(company);
        var unit = await api.NewUnitAsync(floor);
        foreach (var (coverage, place) in new[] { ("Building", building), ("Floor", floor), ("Unit", unit) }) await api.NewAgreementAsync(company, property, "Fill", coverage, place);

        var listed = (await api.Admin.GetAsync($"properties/{property}/agreements")).Data.EnumerateArray().ToDictionary(x => x.GetProperty("coverage").GetString()!, x => x.GetProperty("place"));
        Assert.All(listed.Values, x => Assert.Equal("Building", x.GetProperty("building").GetProperty("en").GetString()));
        Assert.Equal(1, listed["Floor"].GetProperty("floorNumber").GetInt32());
        var code = (await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty("code").GetString();
        Assert.Equal((1, code), (listed["Unit"].GetProperty("floorNumber").GetInt32(), listed["Unit"].GetProperty("unitCode").GetString()));
    }

    [Fact]
    public async Task The_part_has_to_be_in_the_property_and_of_the_kind_that_was_named()
    {
        var company = await api.NewCompanyAsync();
        var (property, building, floor) = await api.NewFloorAsync(company);
        var (_, elsewhere, _) = await api.NewFloorAsync(company);
        var owner = await api.NewOwnerAsync(company);
        Task<ApiResult> Draft(string coverage, Guid? place, Guid? party = null) => api.Admin.PostAsync($"properties/{property}/agreements",
            new { ownerId = party ?? owner, type = "Fill", coverage, placeId = place, referenceNumber = api.Unique("AG"), startDate = "2026-01-01" });

        foreach (var (coverage, place) in new[] { ("Building", elsewhere), ("Building", floor), ("Floor", building), ("Unit", floor), ("Unit", Guid.NewGuid()) })
            Assert.Equal((404, "agreement.place_not_found"), await Draft(coverage, place) is var r ? (r.Status, r.Code) : default);
        Assert.Equal(422, (await Draft("Building", null)).Status);
        Assert.Equal(422, (await Draft("Property", building)).Status);
        Assert.Equal("agreement.party_is_not_owner", (await Draft("Property", null)).Code);

        var stranger = await api.NewOwnerAsync(await api.NewCompanyAsync());
        var (finance, _, _) = await api.NewUserAsync("Finance", company);
        var body = new { ownerId = stranger, type = "Fill", coverage = "Building", placeId = building, referenceNumber = "AG", startDate = "2026-01-01" };
        Assert.Equal("owner.not_found", (await finance.PostAsync($"properties/{property}/agreements", body)).Code);
        Assert.Equal(201, (await Draft("Building", building)).Status);
    }

    [Theory]
    [InlineData("Building")]
    [InlineData("Floor")]
    [InlineData("Unit")]
    public async Task What_an_agreement_covers_cannot_be_deleted_until_it_is_terminated(string coverage)
    {
        var company = await api.NewCompanyAsync();
        var (property, building, floor) = await api.NewFloorAsync(company);
        Guid place;
        string path;
        if (coverage == "Unit") (place, path) = await api.NewUnitAsync(floor) is var unit ? (unit, $"units/{unit}") : default;
        else (place, path) = coverage == "Floor" ? (floor, $"properties/{property}/floors/{floor}") : (building, $"properties/{property}/buildings/{building}");
        var agreement = await api.NewAgreementAsync(company, property, "Management", coverage, place);
        if (coverage == "Building") Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{property}/floors/{floor}")).Status);

        Assert.Equal((422, "agreement.still_covers"), await api.Admin.DeleteAsync(path) is var refused ? (refused.Status, refused.Code) : default);
        await api.SetAgreementStatusAsync(property, agreement, "Terminated");
        Assert.Equal(200, (await api.Admin.DeleteAsync(path)).Status);
        var listed = Assert.Single((await api.Admin.GetAsync($"properties/{property}/agreements")).Data.EnumerateArray());
        Assert.Equal((coverage, System.Text.Json.JsonValueKind.Null), (listed.GetProperty("coverage").GetString(), listed.GetProperty("place").ValueKind));
    }

    [Fact]
    public async Task A_property_with_an_agreement_cannot_be_deleted()
    {
        var company = await api.NewCompanyAsync();
        var (property, owner) = (await api.NewPropertyAsync(company), await api.NewOwnerAsync(company));
        await api.Admin.CreateAsync($"properties/{property}/ownerships", new { ownerId = owner, sharePercentage = 100, effectiveFrom = "2026-01-01" });
        var agreement = await api.Admin.CreateAsync($"properties/{property}/agreements",
            new { ownerId = owner, type = "Lease", coverage = "Property", referenceNumber = "AG", startDate = "2026-01-01" });
        Assert.Equal("agreement.still_covers", (await api.Admin.DeleteAsync($"properties/{property}")).Code);
        await api.SetAgreementStatusAsync(property, agreement, "Terminated");
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{property}")).Status);
    }

    [Fact]
    public async Task Someone_of_one_branch_sees_the_agreements_and_names_of_that_branch_only()
    {
        var company = await api.NewCompanyAsync();
        var (north, south) = (await api.NewBranchAsync(company), await api.NewBranchAsync(company));
        var (northProperty, building, _) = await api.NewFloorAsync(north);
        var (southProperty, southBuilding, _) = await api.NewFloorAsync(south);
        await api.NewAgreementAsync(company, northProperty, "Fill", "Building", building);
        await api.NewAgreementAsync(company, southProperty, "Fill", "Building", southBuilding);
        var (finance, _, _) = await api.NewUserAsync("Finance", south);

        var seen = Assert.Single((await finance.GetAsync("agreements")).Data.GetProperty("items").EnumerateArray());
        Assert.Equal(southProperty, seen.GetProperty("propertyId").GetGuid());
        Assert.Equal(southProperty, Assert.Single((await finance.GetAsync("properties/names")).Data.GetProperty("items").EnumerateArray()).GetProperty("id").GetGuid());
        Assert.Equal(404, (await finance.GetAsync($"properties/{northProperty}/agreements/places")).Status);
    }
}
