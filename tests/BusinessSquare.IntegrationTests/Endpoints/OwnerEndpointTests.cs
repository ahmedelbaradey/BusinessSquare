using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class OwnerEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET owners")]
    public async Task List_searches_by_name()
    {
        var name = api.Unique("Nile Holding");
        await api.Admin.CreateAsync("owners", new { organizationId = await api.NewCompanyAsync(), details = new { type = "Company", nameAr = "شركة النيل", nameEn = name } });
        Assert.Equal(1, (await api.Admin.GetAsync($"owners?search={Uri.EscapeDataString(name)}")).Total);
    }

    [Fact, Covers("GET owners/{id}")]
    public async Task Get_returns_the_owner()
    {
        var company = await api.NewCompanyAsync();
        var data = (await api.Admin.GetAsync($"owners/{await api.NewOwnerAsync(company)}")).Data;
        Assert.Equal(company, data.GetProperty("registeredByOrganizationId").GetGuid());
    }

    [Fact, Covers("POST owners")]
    public async Task Create_checks_the_contact_details()
    {
        var company = await api.NewCompanyAsync();
        await api.NewOwnerAsync(company);
        var wrong = await api.Admin.PostAsync("owners", new { organizationId = company, details = new { type = "Company", nameAr = "أ", nameEn = "A", email = "nope" } });
        Assert.Equal(422, wrong.Status);
        Assert.Equal("details.email", Assert.Single(wrong.Body.GetProperty("errors").EnumerateArray()).GetProperty("field").GetString());
    }

    [Fact, Covers("PUT owners/{id}")]
    public async Task Update_saves_the_details()
    {
        var id = await api.NewOwnerAsync(await api.NewCompanyAsync());
        var version = (await api.Admin.GetAsync($"owners/{id}")).Version;
        var details = new { type = "Individual", nameAr = "مالك", nameEn = "Renamed", phone = "+20 100 000 0000" };
        Assert.Equal(200, (await api.Admin.PutAsync($"owners/{id}", new { details, version })).Status);
        Assert.Equal("Renamed", (await api.Admin.GetAsync($"owners/{id}")).Data.GetProperty("nameEn").GetString());
    }
}
