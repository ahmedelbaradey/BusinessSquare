using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Infrastructure.Persistence;
using BusinessSquare.Modules.Tenancy.Infrastructure.Persistence.Readers;
using BusinessSquare.Modules.Tenancy.Infrastructure.Persistence.Repositories;
using BusinessSquare.Modules.Tenancy.Infrastructure.Services;
using BusinessSquare.Shared.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Tenancy.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTenancyInfrastructure(this IServiceCollection services)
    {
        services.AddModuleDbContext<TenancyDbContext>(TenancyDbContext.Schema);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TenancyUnitOfWork<,>));
        services.AddScoped<TenantRepository>();
        services.AddScoped<TenantMembershipRepository>();
        services.AddScoped<ITenantReader, TenantReader>();
        services.AddScoped<ITenantMemberReader, TenantMemberReader>();
        services.AddScoped<ITenantWriter, TenantWriter>();
        services.AddScoped<ITenantMembershipWriter, TenantMembershipWriter>();
        services.AddScoped<ITenantMembershipDirectory, TenantMembershipDirectory>();
        return services;
    }

    public static Task MigrateAsync(IServiceProvider services, CancellationToken ct) =>
        services.GetRequiredService<TenancyDbContext>().Database.MigrateAsync(ct);
}
