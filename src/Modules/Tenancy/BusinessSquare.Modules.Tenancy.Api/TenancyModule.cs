using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Tenancy.Application;
using BusinessSquare.Modules.Tenancy.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Tenancy.Api;

public static class TenancyModule
{
    public static IServiceCollection AddTenancyModule(this IServiceCollection services) =>
        services.AddModule(AssemblyReference.Assembly, typeof(TenancyModule).Assembly).AddTenancyInfrastructure();

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) => DependencyInjection.MigrateAsync(services, ct);
}
