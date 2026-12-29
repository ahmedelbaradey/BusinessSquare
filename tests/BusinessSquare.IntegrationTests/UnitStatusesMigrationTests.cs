using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BusinessSquare.IntegrationTests;

public class UnitStatusesMigrationTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    /// <summary>Physical, availability, commercial and website status. An asterisk marks a unit that has an image.</summary>
    private static readonly (string Before, string After)[] Agreed =
    [
        ("CoreAndShell Unavailable NotOffered Draft", "AwaitingInspection OffMarket Vacant Hidden"),
        ("UnderFitOut Unavailable Offered Draft", "AwaitingInspection OffMarket Vacant Hidden"),
        ("UnderMaintenance Unavailable NotOffered Unpublished", "UnderMaintenance OffMarket Vacant Hidden"),
        ("Ready Unavailable Leased Draft", "Ready OffMarket Vacant Hidden"),
        ("Ready Available NotOffered Draft", "Ready Open Vacant Hidden"),
        ("Ready Available Offered Published*", "Ready Open Vacant Published"),
        ("Ready Available Offered Published", "Ready Open Vacant Hidden"),
        ("Ready Reserved UnderNegotiation Unpublished", "Ready Open Reserved Hidden"),
        ("Ready Reserved Leased Unpublished", "Ready Open Signed Hidden"),
        ("Ready Occupied Leased Unpublished", "Ready Open Occupied Hidden")
    ];

    [Fact]
    public async Task Existing_units_get_the_agreed_statuses_and_can_go_back()
    {
        var (_, _, floor) = await api.NewFloorAsync(await api.NewCompanyAsync());
        var units = new List<Guid>();
        foreach (var (before, _) in Agreed)
        {
            units.Add(await api.NewUnitAsync(floor));
            if (before.EndsWith('*')) await api.AddPhotoAsync(units[^1]);
        }

        await using var scope = api.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<InventoryDbContext>().Database;
        await database.GetService<IMigrator>().MigrateAsync("Initial");
        for (var i = 0; i < units.Count; i++)
        {
            var s = Agreed[i].Before.TrimEnd('*').Split(' ');
            await api.ExecuteAsync($"""
                UPDATE inventory."Units" SET "PhysicalStatus" = '{s[0]}', "AvailabilityStatus" = '{s[1]}', "CommercialStatus" = '{s[2]}', "PublicationStatus" = '{s[3]}' WHERE "Id" = '{units[i]}'
                """);
        }

        await database.MigrateAsync();
        Assert.Equal(Agreed.Select(x => x.After), await StatusesAsync());

        // Every new combination has to fit the old rules, including a blocked unit and an occupied one under maintenance.
        await api.ExecuteAsync($"""
            UPDATE inventory."Units" SET "AvailabilityStatus" = 'Blocked', "BlockReason" = 'x', "BlockedUntil" = '2026-01-01' WHERE "Id" = '{units[0]}';
            UPDATE inventory."Units" SET "PhysicalStatus" = 'UnderMaintenance' WHERE "Id" = '{units[^1]}';
            """);
        await database.GetService<IMigrator>().MigrateAsync("Initial");
        Assert.Equal(["UnderFitOut Unavailable NotOffered Unpublished", "Ready Occupied Leased Unpublished"], (await StatusesAsync()) is var old ? [old[0], old[^1]] : []);
        await database.MigrateAsync();

        async Task<List<string>> StatusesAsync()
        {
            var statuses = new List<string>();
            foreach (var unit in units)
                statuses.Add(await api.ScalarAsync<string>($"""
                    SELECT concat_ws(' ', "PhysicalStatus", "AvailabilityStatus", "CommercialStatus", "PublicationStatus") FROM inventory."Units" WHERE "Id" = '{unit}'
                    """));
            return statuses;
        }
    }

    [Fact]
    public async Task Roles_people_made_can_still_change_statuses_and_built_in_ones_follow_the_kit()
    {
        var name = api.Unique("Role");
        await api.Admin.CreateAsync("roles", new { name, permissions = new[] { "Units.View", "Units.Edit" } });
        await using var scope = api.Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<IdentityModuleDbContext>().Database;
        Assert.Equal("", await RolesWithAsync(name));

        var builtIn = await BuiltInAsync();
        await database.GetService<IMigrator>().MigrateAsync("EmployeeRoles");
        Assert.Equal("", await BuiltInAsync());
        await database.MigrateAsync();
        Assert.Equal(builtIn, await BuiltInAsync());
        Assert.Equal("Units.ChangeAvailability Units.ChangeCondition", await RolesWithAsync(name));
    }

    private Task<string> RolesWithAsync(string role) => api.ScalarAsync<string>($"""
        SELECT coalesce(string_agg(c."ClaimValue", ' ' ORDER BY c."ClaimValue"), '') FROM identity."Roles" r JOIN identity."RoleClaims" c ON c."RoleId" = r."Id"
        WHERE r."Name" = '{role}' AND c."ClaimValue" LIKE 'Units.Change%'
        """);

    private Task<string> BuiltInAsync() => api.ScalarAsync<string>("""
        SELECT coalesce(string_agg(r."Name" || ' ' || c."ClaimValue", ', ' ORDER BY r."Name", c."ClaimValue"), '') FROM identity."Roles" r JOIN identity."RoleClaims" c ON c."RoleId" = r."Id"
        WHERE r."IsSystem" AND c."ClaimValue" LIKE 'Units.Change%'
        """);
}
