using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Organizations.Application.Abstractions;
using BusinessSquare.Modules.Organizations.Infrastructure.Persistence;
using BusinessSquare.Modules.Organizations.Infrastructure.Persistence.Readers;
using BusinessSquare.Modules.Organizations.Infrastructure.Persistence.Repositories;
using BusinessSquare.Modules.Organizations.Infrastructure.Services;
using BusinessSquare.Shared.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Organizations.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrganizationsInfrastructure(this IServiceCollection services)
    {
        services.AddModuleDbContext<OrganizationsDbContext>(OrganizationsDbContext.Schema);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(OrganizationsUnitOfWork<,>));
        services.AddScoped<OrganizationRepository>();
        services.AddScoped<IOrganizationReader, OrganizationReader>();
        services.AddScoped<IOrganizationWriter, OrganizationWriter>();
        services.AddScoped<IOrganizationDirectory, OrganizationDirectory>();
        return services;
    }

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) =>
        services.GetRequiredService<OrganizationsDbContext>().Database.MigrateAsync(ct);
}
