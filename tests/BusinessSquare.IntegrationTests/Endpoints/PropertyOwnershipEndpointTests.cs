using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

/// <summary>Who owns a property, and the agreements made with them.</summary>
[Collection(EndpointCollection.Name)]
public class PropertyOwnershipEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET properties/{propertyId}/ownerships")]
    public async Task List_names_the_owners()
    {
        var (property, owner, _) = await NewOwnershipAsync();
        var only = await OnlyAsync($"properties/{property}/ownerships");
        Assert.Equal((owner, 60m), (only.GetProperty("ownerId").GetGuid(), only.GetProperty("sharePercentage").GetDecimal()));
    }

    [Fact, Covers("POST properties/{propertyId}/ownerships")]
    public async Task Assign_never_exceeds_100_percent()
    {
        var (property, owner, _) = await NewOwnershipAsync();
        var more = await api.Admin.PostAsync($"properties/{property}/ownerships", new { ownerId = owner, sharePercentage = 41, effectiveFrom = "2026-06-01" });
        Assert.Equal(422, more.Status);
    }

    [Fact, Covers("POST properties/{propertyId}/ownerships/{ownershipId}/end")]
    public async Task End_records_the_last_day()
    {
        var (property, _, ownership) = await NewOwnershipAsync();
        var version = (await OnlyAsync($"properties/{property}/ownerships")).GetProperty("version").GetUInt32();
        Assert.Equal(200, (await api.Admin.PostAsync($"properties/{property}/ownerships/{ownership}/end", new { lastDay = "2026-12-31", version })).Status);
        Assert.Equal("2026-12-31", (await OnlyAsync($"properties/{property}/ownerships")).GetProperty("effectiveTo").GetString());
    }

    [Fact, Covers("GET properties/{propertyId}/agreements")]
    public async Task Agreements_start_as_drafts()
    {
        var (property, _) = await NewAgreementAsync();
        Assert.Equal("Draft", (await OnlyAsync($"properties/{property}/agreements")).GetProperty("status").GetString());
    }

    [Fact, Covers("GET agreements")]
    public async Task Agreements_of_every_property_are_searched_by_reference_owner_type_and_status()
    {
        var (property, _) = await NewAgreementAsync();
        var company = (await api.Admin.GetAsync($"properties/{property}")).Data.GetProperty("operatorOrganizationId").GetGuid();
        var (finance, _, _) = await api.NewUserAsync("Finance", company);
        var found = Assert.Single((await finance.GetAsync("agreements?search=ag-1&type=Lease&status=Draft")).Data.GetProperty("items").EnumerateArray());
        Assert.Equal((property, "Tower"), (found.GetProperty("propertyId").GetGuid(), found.GetProperty("propertyName").GetProperty("en").GetString()));
        Assert.Equal(1, (await finance.GetAsync("agreements?search=owner")).Total);
        foreach (var nothing in new[] { "search=other", "type=Fill", "status=Active" }) Assert.Equal(0, (await finance.GetAsync($"agreements?{nothing}")).Total);
    }

    [Fact, Covers("GET properties/{propertyId}/agreements/places")]
    public async Task Places_are_the_buildings_floors_and_units_of_the_property()
    {
        var company = await api.NewCompanyAsync();
        var (property, building, floor) = await api.NewFloorAsync(company);
        var unit = await api.NewUnitAsync(floor);
        var (finance, _, _) = await api.NewUserAsync("Finance", company);
        var places = (await finance.GetAsync($"properties/{property}/agreements/places")).Data.EnumerateArray().ToList();
        Assert.Equal([(building, "Building"), (floor, "Floor"), (unit, "Unit")], places.Select(x => (x.GetProperty("id").GetGuid(), x.GetProperty("coverage").GetString()!)));
    }

    [Fact, Covers("POST properties/{propertyId}/agreements")]
    public async Task Draft_refuses_an_end_before_the_start()
    {
        await NewAgreementAsync();
        var (property, owner, _) = await NewOwnershipAsync();
        var body = new { ownerId = owner, type = "Lease", coverage = "Property", referenceNumber = "AG-2", startDate = "2026-02-01", endDate = "2026-01-01" };
        Assert.Equal(422, (await api.Admin.PostAsync($"properties/{property}/agreements", body)).Status);
    }

    [Fact, Covers("PUT properties/{propertyId}/agreements/{agreementId}/status")]
    public async Task Change_status_activates_a_draft()
    {
        var (property, agreement) = await NewAgreementAsync();
        var version = (await OnlyAsync($"properties/{property}/agreements")).GetProperty("version").GetUInt32();
        Assert.Equal(200, (await api.Admin.PutAsync($"properties/{property}/agreements/{agreement}/status", new { status = "Active", version })).Status);
        Assert.Equal("Active", (await OnlyAsync($"properties/{property}/agreements")).GetProperty("status").GetString());
    }

    private async Task<JsonElement> OnlyAsync(string path) => Assert.Single((await api.Admin.GetAsync(path)).Data.EnumerateArray());

    private async Task<(Guid Property, Guid Owner, Guid Ownership)> NewOwnershipAsync()
    {
        var company = await api.NewCompanyAsync();
        var (property, owner) = (await api.NewPropertyAsync(company), await api.NewOwnerAsync(company));
        var ownership = await api.Admin.CreateAsync($"properties/{property}/ownerships", new { ownerId = owner, sharePercentage = 60, effectiveFrom = "2026-01-01" });
        return (property, owner, ownership);
    }

    private async Task<(Guid Property, Guid Agreement)> NewAgreementAsync()
    {
        var (property, owner, _) = await NewOwnershipAsync();
        var body = new { ownerId = owner, type = "Lease", coverage = "Property", referenceNumber = "AG-1", startDate = "2026-02-01" };
        return (property, await api.Admin.CreateAsync($"properties/{property}/agreements", body));
    }
}
