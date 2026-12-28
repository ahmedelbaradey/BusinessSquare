using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Identity.Application;
using BusinessSquare.Modules.Identity.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Identity.Api;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration) =>
        services.AddModule(AssemblyReference.Assembly, typeof(IdentityModule).Assembly).AddIdentityInfrastructure(configuration);

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) => DependencyInjection.MigrateAsync(services, ct);
    public static Task SeedAsync(IServiceProvider services, CancellationToken ct) => DependencyInjection.SeedAsync(services, ct);
}
