using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>A role counts only in the company or branch where it was given.</summary>
public class RolesPerBranchTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private const string NewName = "Renamed";

    private async Task<(Guid Company, Guid North, Guid South, Guid NorthProperty, Guid SouthProperty)> NewBranchesAsync()
    {
        var company = await api.NewCompanyAsync();
        var (north, south) = (await api.NewBranchAsync(company), await api.NewBranchAsync(company));
        return (company, north, south, await api.NewPropertyAsync(north), await api.NewPropertyAsync(south));
    }

    private async Task<int> RenameAsync(ApiClient user, Guid property)
    {
        var version = (await api.Admin.GetAsync($"properties/{property}")).Version;
        return (await user.PutAsync($"properties/{property}", new { details = ApiFactory.PropertyDetails(NewName), isActive = true, version })).Status;
    }

    private Task<ApiClient> HireAsync(params object[] organizationRoles) => api.NewUserWithAsync(organizationRoles);

    [Fact]
    public async Task Managing_one_branch_gives_no_rights_in_another_where_you_only_look()
    {
        var (_, north, south, northProperty, southProperty) = await NewBranchesAsync();
        var user = await HireAsync(RoleChoice.In(north, "BranchManager"), RoleChoice.In(south, "CustomerService", "Finance"));

        Assert.Equal(2, (await user.GetAsync("properties")).Total);
        Assert.Equal(200, (await user.GetAsync($"properties/{southProperty}")).Status);
        Assert.Equal(200, await RenameAsync(user, northProperty));
        Assert.Equal(404, await RenameAsync(user, southProperty));
        Assert.Equal("Tower", (await api.Admin.GetAsync($"properties/{southProperty}")).Data.GetProperty("nameEn").GetString());

        // Agreements are Finance's to read, and Finance is held in the south only.
        Assert.Equal(200, (await user.GetAsync($"properties/{southProperty}/agreements")).Status);
        Assert.Equal(404, (await user.GetAsync($"properties/{northProperty}/agreements")).Status);
    }

    [Fact]
    public async Task New_records_can_only_be_added_where_the_role_allows_it()
    {
        var (_, north, south, northProperty, southProperty) = await NewBranchesAsync();
        var user = await HireAsync(RoleChoice.In(north, "BranchManager"), RoleChoice.In(south, "CustomerService"));

        Task<ApiResult> AddBuilding(Guid property) => user.PostAsync($"properties/{property}/buildings", new { code = "B1", nameAr = "مبنى", nameEn = "Building" });
        Task<ApiResult> AddTenant(Guid branch) => user.PostAsync("tenants", new { servicingOrganizationId = branch, nameAr = "مستأجر", nameEn = "Tenant" });
        Assert.Equal((201, 404), ((await AddBuilding(northProperty)).Status, (await AddBuilding(southProperty)).Status));
        Assert.Equal((404, 201), ((await AddTenant(north)).Status, (await AddTenant(south)).Status));
    }

    [Fact]
    public async Task Several_roles_in_one_branch_add_up()
    {
        var (_, north, _, northProperty, _) = await NewBranchesAsync();
        var user = await HireAsync(RoleChoice.In(north, "OperationsManager", "Finance"));
        Assert.Equal(200, await RenameAsync(user, northProperty));
        Assert.Equal(200, (await user.GetAsync($"properties/{northProperty}/agreements")).Status);
        Assert.Equal(1, (await user.GetAsync("properties")).Total);
    }

    [Fact]
    public async Task A_role_in_the_company_covers_every_branch_and_a_branch_can_add_to_it()
    {
        var (company, north, _, northProperty, southProperty) = await NewBranchesAsync();
        var user = await HireAsync(RoleChoice.In(company, "CustomerService"), RoleChoice.In(north, "BranchManager"));
        Assert.Equal(2, (await user.GetAsync("properties")).Total);
        Assert.Equal((200, 404), (await RenameAsync(user, northProperty), await RenameAsync(user, southProperty)));
    }

    [Fact]
    public async Task Me_says_what_you_may_do_in_each_place()
    {
        var (company, north, south, _, _) = await NewBranchesAsync();
        var user = await HireAsync(RoleChoice.In(company, "Finance"), RoleChoice.In(north, "BranchManager"));
        var places = (await user.GetAsync("auth/me")).Data.GetProperty("organizationPermissions").EnumerateArray().ToDictionary(
            x => x.GetProperty("organizationId").GetGuid(), x => x.GetProperty("permissions").EnumerateArray().Select(p => p.GetString()).ToList());

        Assert.Equal(new[] { company, north, south }.Order(), places.Keys.Order());
        Assert.Equal((false, true, false), (places[company].Contains("Units.Edit"), places[north].Contains("Units.Edit"), places[south].Contains("Units.Edit")));
        Assert.Contains("Agreements.View", places[north]);
        Assert.Equal(places[north].Distinct().Count(), places[north].Count);
    }

    [Fact]
    public async Task The_administrator_sees_the_roles_by_place()
    {
        var (company, north, _, _, _) = await NewBranchesAsync();
        var (_, id, email) = await api.NewUserAsync("Finance", company);
        Assert.Equal(200, (await api.Admin.PutAsync($"users/{id}/roles", RoleChoice.Only(RoleChoice.In(company, "Finance"), RoleChoice.In(north, "OperationsManager", "Finance")))).Status);

        var places = (await api.Admin.GetAsync($"users/{id}")).Data.GetProperty("organizationRoles").EnumerateArray().ToDictionary(x => x.GetProperty("organizationId").GetGuid());
        Assert.Equal(["Finance"], Names(places[company]));
        Assert.Equal(["Finance", "OperationsManager"], Names(places[north]));
        Assert.Equal("Branch", places[north].GetProperty("organizationName").GetProperty("en").GetString());

        var listed = (await api.Admin.GetAsync($"users?search={email}")).Data.GetProperty("items")[0];
        Assert.Equal(["Finance", "OperationsManager"], Names(listed));
    }

    private static string[] Names(JsonElement x) => [.. x.GetProperty("roles").EnumerateArray().Select(r => r.GetString()!)];

    [Fact]
    public async Task Taking_a_role_away_works_at_once_even_for_a_token_that_still_carries_it()
    {
        var company = await api.NewCompanyAsync();
        var property = await api.NewPropertyAsync(company);
        var (user, id, _) = await api.NewUserAsync(ApiFactory.Everything, company);
        Assert.Equal(200, (await user.GetAsync($"properties/{property}")).Status);
        await api.ExecuteAsync($"""DELETE FROM identity."OrganizationRoles" WHERE "UserId" = '{id}'""");
        Assert.Equal(404, (await user.GetAsync($"properties/{property}")).Status);
        Assert.Equal(0, (await user.GetAsync("properties")).Total);
    }

    [Fact]
    public async Task Staff_roles_need_a_place_and_the_others_have_none()
    {
        var company = await api.NewCompanyAsync();
        var (_, id, _) = await api.NewUserAsync("Finance", company);
        object[] nowhere = [];
        Assert.Equal("role.needs_organization", (await api.Admin.PutAsync($"users/{id}/roles", new { roles = new[] { "Finance" }, organizationRoles = nowhere })).Code);
        foreach (var role in new[] { "SuperAdmin", "Owner", "TenantAdministrator", "TenantEmployee" })
            Assert.Equal("role.belongs_to_no_organization", (await api.Admin.PutAsync($"users/{id}/roles", RoleChoice.Only(RoleChoice.In(company, role)))).Code);
        Assert.Equal("role.not_found", (await api.Admin.PutAsync($"users/{id}/roles", RoleChoice.Only(RoleChoice.In(company, "Wizard")))).Code);
        Assert.Equal("organization.not_found", (await api.Admin.PutAsync($"users/{id}/roles", RoleChoice.Only(RoleChoice.In(Guid.NewGuid(), "Finance")))).Code);
        // Nothing above changed anything.
        Assert.Equal(["Finance"], Names((await api.Admin.GetAsync($"users/{id}")).Data.GetProperty("organizationRoles")[0]));
    }

    [Fact]
    public async Task Unclear_choices_are_refused()
    {
        var company = await api.NewCompanyAsync();
        var (_, id, _) = await api.NewUserAsync("Finance", company);
        async Task Refused(object body, int status = 422) => Assert.Equal(status, (await api.Admin.PutAsync($"users/{id}/roles", body)).Status);
        await Refused(RoleChoice.Only());
        await Refused(RoleChoice.Only(RoleChoice.In(company)));
        await Refused(RoleChoice.Only(RoleChoice.In(Guid.Empty, "Finance")));
        await Refused(RoleChoice.Only(RoleChoice.In(company, "Finance"), RoleChoice.In(company, "OperationsManager")));
        await Refused(new { roles = Array.Empty<string>(), organizationRoles = new object?[] { null } });
        await Refused(new { roles = Array.Empty<string>(), organizationRoles = new[] { new { organizationId = company, roles = (string[]?)null } } }, 400);
    }
}
