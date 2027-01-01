using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Readers;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;
using BusinessSquare.Modules.Leasing.Infrastructure.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BusinessSquare.Modules.Leasing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddLeasingInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddModuleDbContext<LeasingDbContext>(LeasingDbContext.Schema);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LeasingUnitOfWork<,>));
        services.AddScoped<LeadRepository>();
        services.AddScoped<LeadDeliveryRepository>();
        services.AddScoped<ViewingRepository>();
        services.AddScoped<LeadEmployees>();
        services.AddScoped<ContactMatcher>();
        services.AddScoped<DealKeeper>();
        services.AddScoped<DealAssigner>();
        services.AddScoped<ILeadReader, LeadReader>();
        services.AddScoped<ILeadNames, LeadNames>();
        services.AddScoped<LeadRegistrar>();
        services.AddScoped<ILeadIntake, LeadIntake>();
        services.Configure<SpaceRequestOptions>(configuration.GetSection(SpaceRequestOptions.Section));
        services.AddScoped<ISpaceRequestIntake, SpaceRequestIntake>();
        services.AddScoped<ILeadAssigner, LeadAssigner>();
        services.AddScoped<ILeadContactChooser, LeadContactChooser>();
        services.AddScoped<ILeadDeliverer, LeadDeliverer>();
        services.AddScoped<ViewingEmployees>();
        services.AddScoped<ViewingReporter>();
        services.AddScoped<ViewingHandOver>();
        services.AddScoped<IViewingReader, ViewingReader>();
        services.AddScoped<IViewingNames, ViewingNames>();
        services.AddScoped<IViewingEmployees>(provider => provider.GetRequiredService<ViewingEmployees>());
        services.AddScoped<IViewingPlanner, ViewingPlanner>();
        services.AddScoped<IViewingCloser, ViewingCloser>();
        return services.AddCrm(configuration, environment);
    }

    public static async Task MigrateAsync(IServiceProvider services, CancellationToken ct)
    {
        await services.GetRequiredService<LeasingDbContext>().Database.MigrateAsync(ct);
        await services.MigrateCrmAsync(ct);
    }
}
