using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>What the access table asks for beyond which role reaches which endpoint.</summary>
public class ApprovedAccessTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Super_admins_see_every_customer_but_change_none()
    {
        var company = await api.NewCompanyAsync();
        var owner = await api.NewOwnerAsync(company);
        var (admin, _, _) = await api.NewUserAsync("SuperAdmin");
        Assert.Equal(200, (await admin.GetAsync($"owners/{owner}")).Status);
        Assert.Equal(403, (await admin.PostAsync("owners", Owner(company))).Status);
        Assert.Equal(403, (await admin.PostAsync("tenants", Tenant(company))).Status);
    }

    [Fact]
    public async Task A_super_admin_who_also_works_in_finance_does_so_only_there()
    {
        var (here, elsewhere) = (await api.NewCompanyAsync(), await api.NewCompanyAsync());
        var (_, id, email) = await api.NewUserAsync("SuperAdmin");
        await api.Admin.PutAsync($"users/{id}/roles", new { roles = new[] { "SuperAdmin" }, organizationRoles = RoleChoice.In("Finance", here) });
        var admin = await api.SignInAsync(email);

        Assert.Equal((201, 404), ((await admin.PostAsync("owners", Owner(here))).Status, (await admin.PostAsync("owners", Owner(elsewhere))).Status));
        Assert.Equal((201, 404), ((await admin.PostAsync("tenants", Tenant(here))).Status, (await admin.PostAsync("tenants", Tenant(elsewhere))).Status));
        Assert.Equal(200, (await admin.GetAsync($"organizations/{elsewhere}")).Status);
    }

    [Fact]
    public async Task Me_tells_what_a_super_admin_may_do_everywhere()
    {
        var (admin, _, _) = await api.NewUserAsync("SuperAdmin");
        var everywhere = Names((await admin.GetAsync("auth/me")).Data, "permissionsEverywhere");
        Assert.Contains("Units.Create", everywhere);
        Assert.DoesNotContain("Owners.Manage", everywhere);
        var (management, _, _) = await api.NewUserAsync("Management");
        Assert.Empty(Names((await management.GetAsync("auth/me")).Data, "permissionsEverywhere"));
    }

    [Fact]
    public async Task Management_sees_the_people_and_roles_of_its_own_company_only()
    {
        var (mine, theirs) = (await api.NewCompanyAsync(), await api.NewCompanyAsync());
        var branch = await api.NewBranchAsync(mine);
        var (management, me, _) = await api.NewUserAsync("Management", mine);
        var (_, both, _) = await api.NewUserAsync("Finance", theirs);
        await api.Admin.PutAsync($"users/{both}/roles", RoleChoice.Only(RoleChoice.In(branch, "OperationsManager"), RoleChoice.In(theirs, "Finance")));
        var (_, stranger, _) = await api.NewUserAsync("Finance", theirs);
        var (_, portal, _) = await api.NewUserAsync("Owner");

        var listed = (await management.GetAsync("users?pageSize=100")).Data.GetProperty("items").EnumerateArray().ToDictionary(x => x.GetProperty("id").GetGuid());
        Assert.Equal((true, true, false, false), (listed.ContainsKey(me), listed.ContainsKey(both), listed.ContainsKey(stranger), listed.ContainsKey(portal)));
        Assert.Equal(["OperationsManager"], Names(listed[both], "roles"));

        var place = Assert.Single((await management.GetAsync($"users/{both}")).Data.GetProperty("organizationRoles").EnumerateArray());
        Assert.Equal((branch, "OperationsManager"), (place.GetProperty("organizationId").GetGuid(), Assert.Single(Names(place, "roles"))));
        Assert.Equal((404, 404), ((await management.GetAsync($"users/{stranger}")).Status, (await management.GetAsync($"users/{portal}")).Status));
        Assert.Equal(403, (await management.PutAsync($"users/{both}/roles", RoleChoice.Only("Finance", mine))).Status);
    }

    [Fact]
    public async Task Who_uses_the_portal_is_not_part_of_the_tenants_record()
    {
        var company = await api.NewCompanyAsync();
        var tenant = await api.Admin.CreateAsync("tenants", Tenant(company));
        var (service, _, _) = await api.NewUserAsync("CustomerService", company);
        var (finance, _, _) = await api.NewUserAsync("Finance", company);
        var (stranger, _, _) = await api.NewUserAsync("CustomerService");
        Assert.False((await finance.GetAsync($"tenants/{tenant}")).Data.TryGetProperty("members", out _));
        Assert.Equal((200, 403, 404), ((await service.GetAsync($"tenants/{tenant}/members")).Status, (await finance.GetAsync($"tenants/{tenant}/members")).Status,
            (await stranger.GetAsync($"tenants/{tenant}/members")).Status));
    }

    private static object Owner(Guid company) => new { organizationId = company, details = new { type = "Individual", nameAr = "مالك", nameEn = "Owner" } };
    private static object Tenant(Guid company) => new { servicingOrganizationId = company, nameAr = "مستأجر", nameEn = "Tenant" };
    private static string[] Names(JsonElement x, string field) => [.. x.GetProperty(field).EnumerateArray().Select(r => r.GetString()!)];
}
