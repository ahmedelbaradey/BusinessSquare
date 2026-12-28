using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Readers;
using BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Repositories;
using BusinessSquare.Modules.Ownership.Infrastructure.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Ownership.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOwnershipInfrastructure(this IServiceCollection services)
    {
        services.AddModuleDbContext<OwnershipDbContext>(OwnershipDbContext.Schema);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(OwnershipUnitOfWork<,>));
        services.AddScoped<OwnerRepository>();
        services.AddScoped<PropertyOwnershipRepository>();
        services.AddScoped<AgreementRepository>();
        services.AddScoped<OwnedPropertyLookup>();
        services.AddScoped<IOwnerReader, OwnerReader>();
        services.AddScoped<IOwnerWriter, OwnerWriter>();
        services.AddScoped<IPropertyOwnershipReader, PropertyOwnershipReader>();
        services.AddScoped<IPropertyOwnershipWriter, PropertyOwnershipWriter>();
        services.AddScoped<IAgreementReader, AgreementReader>();
        services.AddScoped<IAgreementWriter, AgreementWriter>();
        return services;
    }

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) =>
        services.GetRequiredService<OwnershipDbContext>().Database.MigrateAsync(ct);
}
