using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BusinessSquare.IntegrationTests;

public class EmployeeRolesMigrationTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Existing_databases_get_the_agreed_names_and_access_and_people_keep_their_role()
    {
        var agreed = await AccessAsync();
        var (_, id, email) = await api.NewUserAsync("LeasingManager");
        await using var scope = api.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<IdentityModuleDbContext>().Database;

        await database.GetService<IMigrator>().MigrateAsync("RolesPerOrganization");
        Assert.Equal("LeasingEmployee", await RoleOfAsync(id));
        await api.ExecuteAsync("""
            DELETE FROM identity."RoleClaims" c USING identity."Roles" r WHERE r."Id" = c."RoleId" AND r."Name" IN ('LeasingEmployee', 'Finance');
            INSERT INTO identity."RoleClaims" ("RoleId", "ClaimType", "ClaimValue") SELECT "Id", 'permission', 'Units.Delete' FROM identity."Roles" WHERE "Name" = 'Finance';
            """);

        await database.MigrateAsync();
        Assert.Equal("LeasingManager", await RoleOfAsync(id));
        Assert.Equal(agreed, await AccessAsync());
        Assert.Equal(200, (await (await api.SignInAsync(email)).GetAsync("tenants")).Status);
    }

    private Task<string> RoleOfAsync(Guid user) => api.ScalarAsync<string>(
        $"""SELECT r."Name" FROM identity."OrganizationRoles" o JOIN identity."Roles" r ON r."Id" = o."RoleId" WHERE o."UserId" = '{user}'""");

    /// <summary>Every built-in role with its permissions, as one text.</summary>
    private Task<string> AccessAsync() => api.ScalarAsync<string>("""
        SELECT string_agg(r."Name" || ' ' || c."ClaimValue", ', ' ORDER BY r."Name", c."ClaimValue")
        FROM identity."Roles" r JOIN identity."RoleClaims" c ON c."RoleId" = r."Id" WHERE r."IsSystem"
        """);
}
