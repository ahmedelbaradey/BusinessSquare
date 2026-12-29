using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Leasing.Application;
using BusinessSquare.Modules.Leasing.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BusinessSquare.Modules.Leasing.Api;

public static class LeasingModule
{
    public static IServiceCollection AddLeasingModule(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment) =>
        services.AddModule(AssemblyReference.Assembly, typeof(LeasingModule).Assembly).AddLeasingInfrastructure(configuration, environment);

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) => DependencyInjection.MigrateAsync(services, ct);
}
