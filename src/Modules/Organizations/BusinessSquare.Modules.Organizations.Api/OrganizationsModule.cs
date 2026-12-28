using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Organizations.Application;
using BusinessSquare.Modules.Organizations.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Organizations.Api;

public static class OrganizationsModule
{
    public static IServiceCollection AddOrganizationsModule(this IServiceCollection services) =>
        services.AddModule(AssemblyReference.Assembly, typeof(OrganizationsModule).Assembly).AddOrganizationsInfrastructure();

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) => DependencyInjection.MigrateAsync(services, ct);
}
