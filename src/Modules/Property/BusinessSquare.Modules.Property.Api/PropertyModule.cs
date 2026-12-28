using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Properties.Application;
using BusinessSquare.Modules.Properties.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Properties.Api;

public static class PropertyModule
{
    public static IServiceCollection AddPropertyModule(this IServiceCollection services) =>
        services.AddModule(AssemblyReference.Assembly, typeof(PropertyModule).Assembly).AddPropertyInfrastructure();

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) => DependencyInjection.MigrateAsync(services, ct);
}
