using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Application.Abstractions;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence.Readers;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence.Repositories;
using BusinessSquare.Modules.Properties.Infrastructure.Services;
using BusinessSquare.Shared.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Properties.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPropertyInfrastructure(this IServiceCollection services)
    {
        services.AddModuleDbContext<PropertyDbContext>(PropertyDbContext.Schema);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PropertyUnitOfWork<,>));
        services.AddScoped<PropertyRepository>();
        services.AddScoped<BuildingRepository>();
        services.AddScoped<FloorRepository>();
        services.AddScoped<PropertyStructureLock>();
        services.AddScoped<IPropertyReader, PropertyReader>();
        services.AddScoped<IPropertyWriter, PropertyWriter>();
        services.AddScoped<IBuildingWriter, BuildingWriter>();
        services.AddScoped<IFloorWriter, FloorWriter>();
        services.AddScoped<IPropertyDirectory, PropertyDirectory>();
        services.AddScoped<IPublicPropertyDirectory, PublicPropertyDirectory>();
        return services;
    }

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) =>
        services.GetRequiredService<PropertyDbContext>().Database.MigrateAsync(ct);
}
