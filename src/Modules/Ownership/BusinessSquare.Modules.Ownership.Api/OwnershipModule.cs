using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Ownership.Application;
using BusinessSquare.Modules.Ownership.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Ownership.Api;

public static class OwnershipModule
{
    public static IServiceCollection AddOwnershipModule(this IServiceCollection services) =>
        services.AddModule(AssemblyReference.Assembly, typeof(OwnershipModule).Assembly).AddOwnershipInfrastructure();

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) => DependencyInjection.MigrateAsync(services, ct);
}
