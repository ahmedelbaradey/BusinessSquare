using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Before this change a role applied in every organization a person was a member of. Nobody may gain or lose access by upgrading.</summary>
public class RolesPerOrganizationMigrationTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Existing_roles_are_kept_in_every_organization_the_person_belonged_to()
    {
        var (first, second) = (await api.NewCompanyAsync(), await api.NewCompanyAsync());
        var (_, staff, staffEmail) = await api.NewUserAsync("Finance", first, second);
        var (_, portal, _) = await api.NewUserAsync("Owner");

        await using var scope = api.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<IdentityModuleDbContext>().Database;
        await database.GetService<IMigrator>().MigrateAsync("Initial");
        Assert.Equal(2L, await CountAsync("OrganizationMemberships", staff));
        Assert.Equal((1L, 1L), (await CountAsync("UserRoles", staff), await CountAsync("UserRoles", portal)));

        await database.MigrateAsync();
        Assert.Equal(2L, await CountAsync("OrganizationRoles", staff));
        Assert.Equal((0L, 1L), (await CountAsync("UserRoles", staff), await CountAsync("UserRoles", portal)));
        Assert.Equal(2, (await (await api.SignInAsync(staffEmail)).GetAsync("organizations")).Total);
        Assert.Equal(200, (await api.Admin.GetAsync("users")).Status);
    }

    private Task<long> CountAsync(string table, Guid user) => api.ScalarAsync<long>($"""SELECT count(*) FROM identity."{table}" WHERE "UserId" = '{user}'""");
}
