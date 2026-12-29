using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class PropertyEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET properties")]
    public async Task List_filters_by_organization()
    {
        var company = await api.NewCompanyAsync();
        await api.NewPropertyAsync(company);
        await api.NewPropertyAsync(company);
        Assert.Equal(2, (await api.Admin.GetAsync($"properties?organizationId={company}")).Total);
    }

    [Fact, Covers("GET properties/names")]
    public async Task Names_are_for_people_who_see_agreements_but_not_properties()
    {
        var company = await api.NewCompanyAsync();
        var (first, second) = (await api.NewPropertyAsync(company), await api.NewPropertyAsync(company));
        await api.NewPropertyAsync(await api.NewCompanyAsync());
        var (finance, _, _) = await api.NewUserAsync("Finance", company);
        Assert.Equal(403, (await finance.GetAsync($"properties/{first}")).Status);
        Assert.Equal(2, (await finance.GetAsync("properties/names")).Total);
        Assert.Equal(1, (await finance.GetAsync($"properties/names?propertyId={second}")).Total);
        Assert.Equal((2, 0), ((await finance.GetAsync("properties/names?search=tow")).Total, (await finance.GetAsync("properties/names?search=t_w")).Total));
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
        Assert.Equal(422, (await api.Admin.PostAsync("properties", new { code = "", details = ApiFactory.PropertyDetails() })).Status);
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
