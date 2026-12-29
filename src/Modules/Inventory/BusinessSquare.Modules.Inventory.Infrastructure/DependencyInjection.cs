using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Readers;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Repositories;
using BusinessSquare.Modules.Inventory.Infrastructure.Services;
using BusinessSquare.Shared.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Inventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryInfrastructure(this IServiceCollection services)
    {
        services.AddModuleDbContext<InventoryDbContext>(InventoryDbContext.Schema);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(InventoryUnitOfWork<,>));
        services.AddScoped<UnitRepository>();
        services.AddScoped<UnitMediaRepository>();
        services.AddScoped<FloorReservation>();
        services.AddScoped<IUnitReader, UnitReader>();
        services.AddScoped<IUnitWriter, UnitWriter>();
        services.AddScoped<IUnitStatusChanger, UnitStatusChanger>();
        services.AddScoped<IUnitMediaReader, UnitMediaReader>();
        services.AddScoped<IUnitMediaWriter, UnitMediaWriter>();
        services.AddOptions<WebsiteOptions>().BindConfiguration(WebsiteOptions.Section);
        services.AddScoped<IPublicUnitReader, PublicUnitReader>();
        services.AddScoped<IPublishedUnitDirectory, PublishedUnitDirectory>();
        services.AddScoped<IUnitDirectory, UnitDirectory>();
        services.AddScoped<IOccupancyDirectory, OccupancyDirectory>();
        return services;
    }

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) =>
        services.GetRequiredService<InventoryDbContext>().Database.MigrateAsync(ct);
}
