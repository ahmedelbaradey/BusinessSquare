using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>Nobody gains rights they were not given, or keeps rights that were taken away.</summary>
public class PrivilegeTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task A_demoted_super_admin_cannot_use_the_old_token_to_take_the_role_back()
    {
        var (former, id, email) = await api.NewUserAsync("SuperAdmin");
        Assert.Equal(200, (await former.GetAsync("users")).Status);
        Assert.Equal(200, (await api.Admin.PutAsync($"users/{id}/roles", RoleChoice.Only("Finance", await api.NewCompanyAsync()))).Status);

        Assert.Equal(401, (await former.PutAsync($"users/{id}/roles", RoleChoice.Only("SuperAdmin"))).Status);
        Assert.Equal(401, (await api.Anonymous().PostAsync("auth/refresh", new { refreshToken = former.RefreshToken })).Status);
        Assert.Equal(403, (await (await api.SignInAsync(email)).GetAsync("users")).Status);
    }

    [Fact]
    public async Task A_permission_taken_from_a_role_is_gone_once_the_token_is_renewed()
    {
        var role = api.Unique("Role");
        var id = await api.Admin.CreateAsync("roles", new { name = role, permissions = new[] { "Units.View", "Tenants.View" } });
        var (user, _, _) = await api.NewUserAsync(role, await api.NewCompanyAsync());
        Assert.Equal(200, (await user.GetAsync("tenants")).Status);

        await api.Admin.PutAsync($"roles/{id}/permissions", new { permissions = new[] { "Units.View" } });
        var renewed = await api.Anonymous().PostAsync("auth/refresh", new { refreshToken = user.RefreshToken });
        user.UseToken(renewed.Data.GetProperty("accessToken").GetString()!);
        Assert.Equal((403, 200), ((await user.GetAsync("tenants")).Status, (await user.GetAsync("units")).Status));
    }

    [Fact]
    public async Task The_super_admin_role_and_system_roles_are_protected()
    {
        var roles = (await api.Admin.GetAsync("roles")).Data.EnumerateArray().ToDictionary(x => x.GetProperty("name").GetString()!, x => x.GetProperty("id").GetGuid());
        Assert.Equal("role.super_admin_is_fixed", (await api.Admin.PutAsync($"roles/{roles["SuperAdmin"]}/permissions", new { permissions = Array.Empty<string>() })).Code);
        Assert.Equal("role.system_role", (await api.Admin.DeleteAsync($"roles/{roles["Finance"]}")).Code);
        Assert.Equal("role.duplicate_name", (await api.Admin.PostAsync("roles", new { name = "superadmin", permissions = Array.Empty<string>() })).Code);
    }

    [Fact]
    public async Task A_role_someone_holds_cannot_be_deleted()
    {
        var name = api.Unique("Role");
        var id = await api.Admin.CreateAsync("roles", new { name, permissions = Array.Empty<string>() });
        var (_, user, _) = await api.NewUserAsync(name);
        Assert.Equal("role.in_use", (await api.Admin.DeleteAsync($"roles/{id}")).Code);
        await api.Admin.PutAsync($"users/{user}/roles", RoleChoice.Only("Finance", await api.NewCompanyAsync()));
        Assert.Equal(200, (await api.Admin.DeleteAsync($"roles/{id}")).Status);
    }

    [Fact]
    public async Task Two_super_admins_suspending_each_other_at_once_cannot_both_succeed()
    {
        // A server of its own, because the other tests' administrators would count too.
        await using var alone = new ApiFactory();
        await alone.InitializeAsync();
        var me = (await alone.Admin.GetAsync("auth/me")).Data.GetProperty("id").GetGuid();
        for (var round = 0; round < 3; round++)
        {
            var (second, id, _) = await alone.NewUserAsync("SuperAdmin");
            var body = new { status = "Suspended", reason = "Dispute" };
            var results = await Task.WhenAll(alone.Admin.PutAsync($"users/{id}/status", body), second.PutAsync($"users/{me}/status", body));
            Assert.Single(results, x => x.Status == 200);
            Assert.Equal(1L, await alone.ScalarAsync<long>(
                """SELECT count(*) FROM identity."Users" u JOIN identity."UserRoles" ur ON ur."UserId" = u."Id" JOIN identity."Roles" r ON r."Id" = ur."RoleId" WHERE r."Name" = 'SuperAdmin' AND u."AccountStatus" = 'Active'"""));
            if (results[0].Status == 200) continue;
            // The second one won; it reactivates the first for the next round.
            await second.PutAsync($"users/{me}/status", new { status = "Active" });
            await second.PutAsync($"users/{id}/roles", RoleChoice.Only("Finance", await alone.NewCompanyAsync()));
            return;
        }
    }

    [Fact]
    public async Task You_cannot_suspend_yourself_and_a_reason_is_needed_for_others()
    {
        var me = (await api.Admin.GetAsync("auth/me")).Data.GetProperty("id").GetGuid();
        Assert.Equal("user.cannot_change_own_status", (await api.Admin.PutAsync($"users/{me}/status", new { status = "Suspended", reason = "x" })).Code);
        var (_, other, _) = await api.NewUserAsync("Finance");
        Assert.Equal(422, (await api.Admin.PutAsync($"users/{other}/status", new { status = "Suspended" })).Status);
    }
}
