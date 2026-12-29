using BusinessSquare.Modules.Identity.Api;
using BusinessSquare.Modules.Inventory.Api;
using BusinessSquare.Modules.Leasing.Api;
using BusinessSquare.Modules.Organizations.Api;
using BusinessSquare.Modules.Ownership.Api;
using BusinessSquare.Modules.Properties.Api;
using BusinessSquare.Modules.Tenancy.Api;

namespace BusinessSquare.Api.Setup;

internal static class DatabaseInitialization
{
    /// <summary>Applies migrations when Database:MigrateOnStartup is set (development), then ensures reference data exists.</summary>
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var ct = app.Lifetime.ApplicationStopping;

        if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
        {
            await IdentityModule.MigrateAsync(services, ct);
            await OrganizationsModule.MigrateAsync(services, ct);
            await TenancyModule.MigrateAsync(services, ct);
            await PropertyModule.MigrateAsync(services, ct);
            await InventoryModule.MigrateAsync(services, ct);
            await OwnershipModule.MigrateAsync(services, ct);
            await LeasingModule.MigrateAsync(services, ct);
        }
        await IdentityModule.SeedAsync(services, ct);
    }
}
