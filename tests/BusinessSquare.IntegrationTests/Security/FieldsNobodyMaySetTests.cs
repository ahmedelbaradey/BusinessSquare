using System.Text.Json;
using BusinessSquare.IntegrationTests.Samples;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>Extra fields slipped into a request must not change what the caller has no business changing.</summary>
public class FieldsNobodyMaySetTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private static readonly Guid Chosen = Guid.Parse("11111111-1111-4111-8111-111111111111");

    [Fact]
    public async Task A_new_unit_starts_unpublished_with_its_own_id_and_the_floors_operator()
    {
        var (world, other) = (await World.CreateAsync(api), await api.NewCompanyAsync());
        var body = RequestSamples.Body("POST units", world, api.Unique("X"));
        body["id"] = Chosen;
        body["operatorOrganizationId"] = other;
        body["propertyId"] = Guid.NewGuid();
        body["publicationStatus"] = "Published";
        body["availabilityStatus"] = "Occupied";
        body["isDeleted"] = true;
        var id = await api.Admin.CreateAsync("units", body);
        Assert.NotEqual(Chosen, id);
        var unit = (await api.Admin.GetAsync($"units/{id}")).Data;
        Assert.Equal(("Draft", "Unavailable", world.Property),
            (Text(unit, "publicationStatus"), Text(unit, "availabilityStatus"), unit.GetProperty("propertyId").GetGuid()));
        Assert.Equal(world.Company, await api.ScalarAsync<Guid>($"SELECT \"OperatorOrganizationId\" FROM inventory.\"Units\" WHERE \"Id\" = '{id}'"));
    }

    [Fact]
    public async Task Editing_a_property_cannot_hand_it_to_another_company()
    {
        var (world, other) = (await World.CreateAsync(api), await api.NewCompanyAsync());
        var body = RequestSamples.Body("PUT properties/{id}", world, "X", (await api.Admin.GetAsync($"properties/{world.Property}")).Version);
        body["operatorOrganizationId"] = other;
        body["code"] = "TAKEN-OVER";
        body["operatingModel"] = "CompanyOwned";
        Assert.Equal(200, (await api.Admin.PutAsync($"properties/{world.Property}", body)).Status);
        var after = (await api.Admin.GetAsync($"properties/{world.Property}")).Data;
        Assert.Equal((world.Company, "MasterLease"), (after.GetProperty("operatorOrganizationId").GetGuid(), Text(after, "operatingModel")));
        Assert.NotEqual("TAKEN-OVER", Text(after, "code"));
    }

    [Fact]
    public async Task A_new_role_is_never_a_system_role_and_a_new_user_has_only_the_roles_given()
    {
        var name = api.Unique("Role");
        await api.Admin.CreateAsync("roles", new { name, permissions = new[] { "Units.View" }, isSystem = true, id = Chosen });
        var role = (await api.Admin.GetAsync("roles")).Data.EnumerateArray().Single(x => Text(x, "name") == name);
        Assert.False(role.GetProperty("isSystem").GetBoolean());

        var company = await api.NewCompanyAsync();
        var body = RequestSamples.Body("POST users", World.Missing() with { Company = company }, api.Unique("extra"));
        body["isSuperAdmin"] = true;
        body["permissions"] = JsonSerializer.SerializeToNode(new[] { "Units.Delete" });
        body["accessFailedCount"] = -1000;
        var user = (await api.Admin.GetAsync($"users/{await api.Admin.CreateAsync("users", body)}")).Data;
        Assert.Empty(user.GetProperty("roles").EnumerateArray());
        var place = Assert.Single(user.GetProperty("organizationRoles").EnumerateArray());
        Assert.Equal(company, place.GetProperty("organizationId").GetGuid());
        Assert.Equal(["Finance"], place.GetProperty("roles").EnumerateArray().Select(x => x.GetString()));
    }

    [Fact]
    public async Task A_branch_stays_a_branch_of_its_company()
    {
        var (company, other) = (await api.NewCompanyAsync(), await api.NewCompanyAsync());
        var branch = await api.NewBranchAsync(company);
        var version = (await api.Admin.GetAsync($"organizations/{branch}")).Version;
        await api.Admin.PutAsync($"organizations/{branch}",
            new { nameAr = "فرع", nameEn = "Branch", isActive = true, version, type = "OperatingCompany", parentOrganizationId = other });
        var after = (await api.Admin.GetAsync($"organizations/{branch}")).Data;
        Assert.Equal(("Branch", company), (Text(after, "type"), after.GetProperty("parentOrganizationId").GetGuid()));
    }

    private static string Text(JsonElement record, string field) => record.GetProperty(field).GetString()!;
}
