using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BusinessSquare.IntegrationTests;

public class LeasingPermissionsMigrationTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Built_in_roles_that_already_exist_get_what_new_ones_start_with()
    {
        await using var scope = api.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<IdentityModuleDbContext>().Database;
        var seeded = await RolesAsync();
        Assert.Contains("Sales Leads.ViewOwn, Sales Viewings.ManageOwn", seeded);
        await database.GetService<IMigrator>().MigrateAsync("UnitStatusPermissions");
        Assert.Equal("", await RolesAsync());
        await database.MigrateAsync();
        Assert.Equal(seeded, await RolesAsync());
    }

    private Task<string> RolesAsync() => api.ScalarAsync<string>("""
        SELECT coalesce(string_agg(r."Name" || ' ' || c."ClaimValue", ', ' ORDER BY r."Name", c."ClaimValue"), '') FROM identity."Roles" r JOIN identity."RoleClaims" c ON c."RoleId" = r."Id"
        WHERE r."IsSystem" AND c."ClaimValue" SIMILAR TO '(Leads|Viewings).%'
        """);
}
