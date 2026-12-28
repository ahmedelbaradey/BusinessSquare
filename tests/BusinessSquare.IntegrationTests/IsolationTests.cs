using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Knowing an id, or claiming an organization, must never be enough to reach someone else's data.</summary>
public class IsolationTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Another_companys_records_do_not_exist_for_you()
    {
        var (mine, theirs) = (await api.NewCompanyAsync(), await api.NewCompanyAsync());
        var (property, building, floor) = await api.NewFloorAsync(theirs);
        var unit = await api.NewUnitAsync(floor);
        var owner = await api.NewOwnerAsync(theirs);
        var tenant = await api.Admin.CreateAsync("tenants", new { servicingOrganizationId = theirs, nameAr = "مستأجر", nameEn = "Tenant" });
        var (user, _, _) = await api.NewUserAsync("Management", mine);

        foreach (var path in new[]
        {
            $"organizations/{theirs}", $"properties/{property}", $"units/{unit}", $"owners/{owner}", $"tenants/{tenant}",
            $"properties/{property}/ownerships", $"properties/{property}/agreements"
        })
            Assert.True((await user.GetAsync(path)).Status == 404, path);

        foreach (var path in new[] { "properties", "units", "owners", "tenants" })
            Assert.True((await user.GetAsync(path)).Total == 0, path);

        Assert.Equal(404, (await user.DeleteAsync($"units/{unit}")).Status);
        Assert.Equal(404, (await user.DeleteAsync($"properties/{property}/floors/{floor}")).Status);
        Assert.Equal(404, (await user.PutAsync($"units/{unit}/physical-status", new { status = "UnderFitOut", version = 1 })).Status);
        Assert.Equal(404, (await user.PostAsync($"properties/{property}/buildings/{building}/floors", new { number = 9 })).Status);

        var summary = (await user.GetAsync("dashboard/summary")).Data;
        Assert.Equal(0, summary.GetProperty("totalProperties").GetInt32());
        Assert.Equal(0, summary.GetProperty("totalUnits").GetInt32());
    }

    [Fact]
    public async Task An_organization_named_in_the_request_is_checked_not_trusted()
    {
        var (mine, theirs) = (await api.NewCompanyAsync(), await api.NewCompanyAsync());
        var (_, _, theirFloor) = await api.NewFloorAsync(theirs);
        var theirOwner = await api.NewOwnerAsync(theirs);
        var myProperty = await api.NewPropertyAsync(mine);
        var (user, _, _) = await api.NewUserAsync("Management", mine);
        user.Http.DefaultRequestHeaders.Add("X-Tenant-Id", theirs.ToString());
        user.Http.DefaultRequestHeaders.Add("X-Organization-Id", theirs.ToString());

        Assert.Equal(404, (await user.PostAsync("properties", new { operatorOrganizationId = theirs, code = "X", operatingModel = "MasterLease", details = ApiFactory.PropertyDetails() })).Status);
        Assert.Equal(404, (await user.PostAsync("units", new { floorId = theirFloor, code = "X", details = ApiFactory.UnitDetails() })).Status);
        Assert.Equal(404, (await user.PostAsync("tenants", new { servicingOrganizationId = theirs, nameAr = "x", nameEn = "x" })).Status);
        Assert.Equal(404, (await user.PostAsync("owners", new { organizationId = theirs, details = new { type = "Company", nameAr = "x", nameEn = "x" } })).Status);
        Assert.Equal(404, (await user.PostAsync("organizations", new { code = "X", nameAr = "x", nameEn = "x", parentOrganizationId = theirs })).Status);
        Assert.Equal(403, (await user.PostAsync("organizations", new { code = "X", nameAr = "x", nameEn = "x" })).Status);
        Assert.Equal(404, (await user.PostAsync($"properties/{myProperty}/ownerships", new { ownerId = theirOwner, sharePercentage = 10, effectiveFrom = "2026-01-01" })).Status);
        Assert.Equal(0, (await user.GetAsync($"properties?organizationId={theirs}")).Total);
        Assert.Equal(1, (await user.GetAsync("properties")).Total);
    }

    [Fact]
    public async Task A_company_sees_its_branches_but_a_branch_sees_only_itself()
    {
        var company = await api.NewCompanyAsync();
        var (north, south) = (await api.NewBranchAsync(company), await api.NewBranchAsync(company));
        await api.NewPropertyAsync(company);
        var northProperty = await api.NewPropertyAsync(north);
        var southProperty = await api.NewPropertyAsync(south);

        var (manager, _, _) = await api.NewUserAsync("Management", company);
        Assert.Equal(3, (await manager.GetAsync("properties")).Total);

        var (branch, _, _) = await api.NewUserAsync("BranchManager", north);
        Assert.Equal(1, (await branch.GetAsync("properties")).Total);
        Assert.Equal(200, (await branch.GetAsync($"properties/{northProperty}")).Status);
        Assert.Equal(404, (await branch.GetAsync($"properties/{southProperty}")).Status);
    }

    [Fact]
    public async Task A_branch_sees_who_owns_its_property_but_not_the_companys_owner_register()
    {
        var company = await api.NewCompanyAsync();
        var branch = await api.NewBranchAsync(company);
        var property = await api.NewPropertyAsync(branch);
        var owner = await api.NewOwnerAsync(company);
        await api.Admin.CreateAsync($"properties/{property}/ownerships", new { ownerId = owner, sharePercentage = 100, effectiveFrom = "2026-01-01" });
        var (user, _, _) = await api.NewUserAsync("BranchManager", branch);

        Assert.Equal(1, (await user.GetAsync($"properties/{property}/ownerships")).Data.GetArrayLength());
        Assert.Equal(404, (await user.GetAsync($"owners/{owner}")).Status);
        Assert.Equal(0, (await user.GetAsync("owners")).Total);
    }

    [Fact]
    public async Task Losing_a_membership_takes_effect_with_the_token_still_valid()
    {
        var company = await api.NewCompanyAsync();
        var property = await api.NewPropertyAsync(company);
        var (user, id, _) = await api.NewUserAsync("Management", company);
        Assert.Equal(200, (await user.GetAsync($"properties/{property}")).Status);
        await api.Admin.PutAsync($"users/{id}/memberships", new { organizationIds = Array.Empty<Guid>() });
        Assert.Equal(404, (await user.GetAsync($"properties/{property}")).Status);
    }

    [Fact]
    public async Task A_user_without_memberships_sees_nothing()
    {
        await api.NewPropertyAsync(await api.NewCompanyAsync());
        var (user, _, _) = await api.NewUserAsync("Management");
        Assert.Equal(0, (await user.GetAsync("properties")).Total);
        Assert.Equal(0, (await user.GetAsync("organizations")).Total);
    }

    [Fact]
    public async Task Roles_limit_what_can_be_done_inside_your_own_organization()
    {
        var company = await api.NewCompanyAsync();
        var (_, _, floor) = await api.NewFloorAsync(company);
        var unit = await api.NewUnitAsync(floor);

        var (finance, _, _) = await api.NewUserAsync("Finance", company);
        Assert.Equal(200, (await finance.GetAsync($"units/{unit}")).Status);
        Assert.Equal(403, (await finance.DeleteAsync($"units/{unit}")).Status);
        Assert.Equal(403, (await finance.PostAsync("properties", new { })).Status);

        var (operations, _, _) = await api.NewUserAsync("Operations", company);
        Assert.Equal(403, (await operations.PostAsync($"units/{unit}/publish", new { version = 1 })).Status);

        foreach (var role in new[] { "Owner", "TenantAdministrator", "TenantEmployee" })
        {
            var (portalUser, _, _) = await api.NewUserAsync(role, company);
            foreach (var path in new[] { "dashboard/summary", "properties", "units", "owners", "tenants", "organizations", "users" })
                Assert.True((await portalUser.GetAsync(path)).Status == 403, $"{role} reached {path}");
        }
    }

    [Fact]
    public async Task Only_a_super_admin_manages_users_and_roles()
    {
        var (manager, id, _) = await api.NewUserAsync("Management", await api.NewCompanyAsync());
        Assert.Equal(403, (await manager.GetAsync("users")).Status);
        Assert.Equal(403, (await manager.GetAsync("roles")).Status);
        Assert.Equal(403, (await manager.PutAsync($"users/{id}/roles", new { roles = new[] { "SuperAdmin" } })).Status);
    }
}
