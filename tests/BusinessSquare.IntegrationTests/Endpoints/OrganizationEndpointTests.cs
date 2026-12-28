using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class OrganizationEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET organizations")]
    public async Task List_searches_by_code()
    {
        var code = api.Unique("FIND");
        await api.Admin.CreateAsync("organizations", new { code, nameAr = "شركة", nameEn = "Company" });
        Assert.Equal(1, (await api.Admin.GetAsync($"organizations?search={code}")).Total);
    }

    [Fact, Covers("GET organizations/{id}")]
    public async Task Get_tells_a_branch_from_a_company()
    {
        var company = await api.NewCompanyAsync();
        var branch = (await api.Admin.GetAsync($"organizations/{await api.NewBranchAsync(company)}")).Data;
        Assert.Equal(("Branch", company), (branch.GetProperty("type").GetString(), branch.GetProperty("parentOrganizationId").GetGuid()));
    }

    [Fact, Covers("POST organizations")]
    public async Task Create_refuses_a_code_already_in_use()
    {
        var body = new { code = api.Unique("ONCE"), nameAr = "شركة", nameEn = "Company" };
        await api.Admin.CreateAsync("organizations", body);
        Assert.Equal((409, "common.duplicate"), await api.Admin.PostAsync("organizations", body) is var again ? (again.Status, again.Code) : default);
    }

    [Fact, Covers("PUT organizations/{id}")]
    public async Task Update_saves_the_new_names()
    {
        var id = await api.NewCompanyAsync();
        var version = (await api.Admin.GetAsync($"organizations/{id}")).Version;
        Assert.Equal(200, (await api.Admin.PutAsync($"organizations/{id}", new { nameAr = "جديد", nameEn = "Renamed", isActive = true, version })).Status);
        Assert.Equal("Renamed", (await api.Admin.GetAsync($"organizations/{id}")).Data.GetProperty("nameEn").GetString());
    }
}
