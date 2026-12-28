using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

[Collection(EndpointCollection.Name)]
public class TenantEndpointTests(ApiFactory api)
{
    [Fact, Covers("GET tenants")]
    public async Task List_searches_by_name()
    {
        var name = api.Unique("Delta Trading");
        await NewTenantAsync(name);
        Assert.Equal(1, (await api.Admin.GetAsync($"tenants?search={Uri.EscapeDataString(name)}")).Total);
    }

    [Fact, Covers("GET tenants/{id}")]
    public async Task Get_returns_the_tenant() =>
        Assert.Equal("Delta", (await api.Admin.GetAsync($"tenants/{await NewTenantAsync("Delta")}")).Data.GetProperty("nameEn").GetString());

    [Fact, Covers("POST tenants")]
    public async Task Create_starts_an_active_tenant() =>
        Assert.Equal("Active", (await api.Admin.GetAsync($"tenants/{await NewTenantAsync("Delta")}")).Data.GetProperty("status").GetString());

    [Fact, Covers("PUT tenants/{id}")]
    public async Task Update_can_suspend_a_tenant()
    {
        var id = await NewTenantAsync("Delta");
        var version = (await api.Admin.GetAsync($"tenants/{id}")).Version;
        Assert.Equal(200, (await api.Admin.PutAsync($"tenants/{id}", new { nameAr = "دلتا", nameEn = "Delta", status = "Suspended", version })).Status);
        Assert.Equal("Suspended", (await api.Admin.GetAsync($"tenants/{id}")).Data.GetProperty("status").GetString());
    }

    [Fact, Covers("POST tenants/{id}/members")]
    public async Task Add_member_gives_a_user_access()
    {
        var (tenant, user) = await NewMemberAsync();
        var member = Assert.Single((await api.Admin.GetAsync($"tenants/{tenant}")).Data.GetProperty("members").EnumerateArray());
        Assert.Equal(user, member.GetProperty("userId").GetGuid());
        Assert.Equal(404, (await api.Admin.PostAsync($"tenants/{tenant}/members", new { userId = Guid.NewGuid(), role = "Employee" })).Status);
    }

    [Fact, Covers("DELETE tenants/{id}/members/{userId}")]
    public async Task Remove_member_takes_it_away()
    {
        var (tenant, user) = await NewMemberAsync();
        Assert.Equal(200, (await api.Admin.DeleteAsync($"tenants/{tenant}/members/{user}")).Status);
        Assert.Equal(0, (await api.Admin.GetAsync($"tenants/{tenant}")).Data.GetProperty("members").GetArrayLength());
    }

    private async Task<Guid> NewTenantAsync(string name) =>
        await api.Admin.CreateAsync("tenants", new { servicingOrganizationId = await api.NewCompanyAsync(), nameAr = "دلتا", nameEn = name });

    private async Task<(Guid Tenant, Guid User)> NewMemberAsync()
    {
        var (tenant, (_, user, _)) = (await NewTenantAsync("Delta"), await api.NewUserAsync("TenantAdministrator"));
        Assert.Equal(200, (await api.Admin.PostAsync($"tenants/{tenant}/members", new { userId = user, role = "Administrator" })).Status);
        return (tenant, user);
    }
}
