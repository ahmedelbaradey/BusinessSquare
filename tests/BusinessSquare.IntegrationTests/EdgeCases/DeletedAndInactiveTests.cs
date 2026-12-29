using Xunit;

namespace BusinessSquare.IntegrationTests.EdgeCases;

public class DeletedAndInactiveTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task A_deleted_unit_is_gone_everywhere_but_stays_in_the_database()
    {
        var (property, building, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        var unit = await api.NewUnitAsync(floor);
        Assert.Equal(200, (await api.Admin.DeleteAsync($"units/{unit}")).Status);

        Assert.Equal(404, (await api.Admin.GetAsync($"units/{unit}")).Status);
        Assert.Equal(404, (await api.Admin.DeleteAsync($"units/{unit}")).Status);
        Assert.Equal(404, (await api.Admin.PostAsync($"units/{unit}/publish", new { version = 1 })).Status);
        Assert.Equal(0, (await api.Admin.GetAsync($"units?propertyId={property}")).Total);
        Assert.True(await api.ScalarAsync<bool>($"SELECT \"IsDeleted\" FROM inventory.\"Units\" WHERE \"Id\" = '{unit}'"));

        // With the unit gone, the structure can be taken down from the inside out.
        Assert.Equal("building.not_empty", (await api.Admin.DeleteAsync($"properties/{property}/buildings/{building}")).Code);
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{property}/floors/{floor}")).Status);
        Assert.Equal("property.not_empty", (await api.Admin.DeleteAsync($"properties/{property}")).Code);
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{property}/buildings/{building}")).Status);
        Assert.Equal(200, (await api.Admin.DeleteAsync($"properties/{property}")).Status);
    }

    [Theory]
    [InlineData(4, 200)] // available and offered
    [InlineData(6, 422)] // reserved
    [InlineData(7, 422)] // leased
    [InlineData(8, 422)] // occupied
    public async Task A_unit_someone_counts_on_cannot_be_deleted(int steps, int status)
    {
        var unit = await api.NewUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
        await api.MoveUnitAsync(unit, [.. ApiFactory.MakeAvailable.Concat(ApiFactory.Occupy).Take(steps)]);
        Assert.Equal(status, (await api.Admin.DeleteAsync($"units/{unit}")).Status);
    }

    [Fact]
    public async Task Nothing_new_can_be_opened_under_an_inactive_company_and_its_staff_lose_sight_of_it()
    {
        var company = await api.NewCompanyAsync();
        var property = await api.NewPropertyAsync(company);
        var (manager, _, _) = await api.NewUserAsync(ApiFactory.Everything, company);
        var version = (await api.Admin.GetAsync($"organizations/{company}")).Version;
        await api.Admin.PutAsync($"organizations/{company}", new { nameAr = "شركة", nameEn = "Company", isActive = false, version });

        Assert.Equal(404, (await manager.GetAsync($"properties/{property}")).Status);
        Assert.Equal(404, (await api.Admin.PostAsync("owners", new { organizationId = company, details = new { type = "Company", nameAr = "x", nameEn = "x" } })).Status);
        Assert.Equal(404, (await api.Admin.PostAsync("tenants", new { servicingOrganizationId = company, nameAr = "x", nameEn = "x" })).Status);
        Assert.Equal(404, (await api.Admin.PostAsync("properties", new { operatorOrganizationId = company, code = "X", operatingModel = "CompanyOwned", details = ApiFactory.PropertyDetails() })).Status);
    }

    [Fact]
    public async Task A_branch_cannot_have_branches()
    {
        var branch = await api.NewBranchAsync(await api.NewCompanyAsync());
        Assert.Equal("organization.branch_parent_must_be_company",
            (await api.Admin.PostAsync("organizations", new { code = api.Unique("B"), nameAr = "x", nameEn = "x", parentOrganizationId = branch })).Code);
    }

    [Fact]
    public async Task A_member_removed_from_a_tenant_can_be_added_again()
    {
        var tenant = await api.Admin.CreateAsync("tenants", new { servicingOrganizationId = await api.NewCompanyAsync(), nameAr = "x", nameEn = "x" });
        var (_, userId, email) = await api.NewUserAsync("TenantEmployee");
        Task<ApiResult> Add() => api.Admin.PostAsync($"tenants/{tenant}/members", new { email, role = "Employee" });
        Assert.Equal((200, "tenant.already_member"), ((await Add()).Status, (await Add()).Code));
        Assert.Equal(200, (await api.Admin.DeleteAsync($"tenants/{tenant}/members/{userId}")).Status);
        Assert.Equal(404, (await api.Admin.DeleteAsync($"tenants/{tenant}/members/{userId}")).Status);
        Assert.Equal(200, (await Add()).Status);
    }
}
