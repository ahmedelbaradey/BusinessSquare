using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Inventory.Application;
using BusinessSquare.Modules.Inventory.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Inventory.Api;

public static class InventoryModule
{
    public static IServiceCollection AddInventoryModule(this IServiceCollection services) =>
        services.AddModule(AssemblyReference.Assembly, typeof(InventoryModule).Assembly).AddInventoryInfrastructure();

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) => DependencyInjection.MigrateAsync(services, ct);
}
