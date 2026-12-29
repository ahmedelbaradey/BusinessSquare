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

    [Fact]
    public async Task Get_names_the_company_that_serves_the_tenant() => Assert.Equal("Company",
        (await api.Admin.GetAsync($"tenants/{await NewTenantAsync("Delta")}")).Data.GetProperty("servicingOrganizationName").GetProperty("en").GetString());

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

    [Fact, Covers("GET tenants/{id}/members")]
    public async Task List_members_names_them()
    {
        var tenant = await NewTenantAsync("Delta");
        var (_, _, email) = await api.NewUserAsync("TenantEmployee");
        await api.Admin.PostAsync($"tenants/{tenant}/members", new { email, role = "Employee" });
        var member = Assert.Single((await api.Admin.GetAsync($"tenants/{tenant}/members")).Data.EnumerateArray());
        Assert.Equal(email, member.GetProperty("profile").GetProperty("email").GetString());
    }

    [Fact, Covers("POST tenants/{id}/members")]
    public async Task Add_member_gives_a_user_access()
    {
        var (tenant, user, email) = await NewMemberAsync();
        var member = Assert.Single((await api.Admin.GetAsync($"tenants/{tenant}/members")).Data.EnumerateArray());
        Assert.Equal(user, member.GetProperty("userId").GetGuid());
        Assert.Equal((email, "Test User"), (member.GetProperty("profile").GetProperty("email").GetString(), member.GetProperty("profile").GetProperty("fullName").GetString()));
        Assert.Equal("user.not_found", (await api.Admin.PostAsync($"tenants/{tenant}/members", new { email = "nobody@test.local", role = "Employee" })).Code);
    }

    [Fact]
    public async Task Add_member_finds_the_email_however_it_is_written()
    {
        var (tenant, (_, _, email)) = (await NewTenantAsync("Delta"), await api.NewUserAsync("TenantEmployee"));
        Assert.Equal(200, (await api.Admin.PostAsync($"tenants/{tenant}/members", new { email = email.ToUpperInvariant(), role = "Employee" })).Status);
    }

    [Fact]
    public async Task Someone_who_cannot_see_the_tenant_does_not_learn_who_has_an_account()
    {
        var (tenant, (_, _, known)) = (await NewTenantAsync("Delta"), await api.NewUserAsync("TenantEmployee"));
        var (stranger, _, _) = await api.NewUserAsync("CustomerService", await api.NewCompanyAsync());
        foreach (var email in new[] { known, "nobody@test.local" })
            Assert.Equal("tenant.not_found", (await stranger.PostAsync($"tenants/{tenant}/members", new { email, role = "Employee" })).Code);
    }

    [Fact, Covers("DELETE tenants/{id}/members/{userId}")]
    public async Task Remove_member_takes_it_away()
    {
        var (tenant, user, _) = await NewMemberAsync();
        Assert.Equal(200, (await api.Admin.DeleteAsync($"tenants/{tenant}/members/{user}")).Status);
        Assert.Equal(0, (await api.Admin.GetAsync($"tenants/{tenant}/members")).Data.GetArrayLength());
    }

    private async Task<Guid> NewTenantAsync(string name) =>
        await api.Admin.CreateAsync("tenants", new { servicingOrganizationId = await api.NewCompanyAsync(), nameAr = "دلتا", nameEn = name });

    private async Task<(Guid Tenant, Guid User, string Email)> NewMemberAsync()
    {
        var (tenant, (_, user, email)) = (await NewTenantAsync("Delta"), await api.NewUserAsync("TenantAdministrator"));
        Assert.Equal(200, (await api.Admin.PostAsync($"tenants/{tenant}/members", new { email, role = "Administrator" })).Status);
        return (tenant, user, email);
    }
}
