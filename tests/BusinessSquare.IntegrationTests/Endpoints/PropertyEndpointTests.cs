using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class PropertyEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET properties")]
    public async Task List_filters_by_organization_and_model()
    {
        var company = await api.NewCompanyAsync();
        await api.NewPropertyAsync(company, "MasterLease");
        await api.NewPropertyAsync(company, "RevenueShare");
        Assert.Equal(2, (await api.Admin.GetAsync($"properties?organizationId={company}")).Total);
        Assert.Equal(1, (await api.Admin.GetAsync($"properties?organizationId={company}&operatingModel=RevenueShare")).Total);
    }

    [Fact, Covers("GET properties/{id}")]
    public async Task Get_returns_the_property()
    {
        var id = await api.NewPropertyAsync(await api.NewCompanyAsync());
        Assert.Equal("Tower", (await api.Admin.GetAsync($"properties/{id}")).Data.GetProperty("nameEn").GetString());
    }

    [Fact, Covers("POST properties")]
    public async Task Create_starts_an_active_property()
    {
        var id = await api.NewPropertyAsync(await api.NewCompanyAsync());
        Assert.True((await api.Admin.GetAsync($"properties/{id}")).Data.GetProperty("isActive").GetBoolean());
        Assert.Equal(422, (await api.Admin.PostAsync("properties", new { code = "", details = ApiFactory.PropertyDetails(), operatingModel = "MasterLease" })).Status);
    }

    [Fact, Covers("PUT properties/{id}")]
    public async Task Update_saves_the_details()
    {
        var id = await api.NewPropertyAsync(await api.NewCompanyAsync());
        var version = (await api.Admin.GetAsync($"properties/{id}")).Version;
        Assert.Equal(200, (await api.Admin.PutAsync($"properties/{id}", new { details = ApiFactory.PropertyDetails("New name"), isActive = false, version })).Status);
        var data = (await api.Admin.GetAsync($"properties/{id}")).Data;
        Assert.Equal(("New name", false), (data.GetProperty("nameEn").GetString(), data.GetProperty("isActive").GetBoolean()));
    }

    [Fact, Covers("DELETE properties/{id}")]
    public async Task Delete_removes_an_empty_property()
    {
        var id = await api.NewPropertyAsync(await api.NewCompanyAsync());
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{id}")).Status);
        Assert.Equal(404, (await api.Admin.GetAsync($"properties/{id}")).Status);
    }
}
