using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Infrastructure.Crm;
using BusinessSquare.Modules.Leasing.Infrastructure.StandInCrm;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BusinessSquare.Modules.Leasing.Infrastructure;

internal static class CrmRegistration
{
    public static IServiceCollection AddCrm(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.Configure<CrmOptions>(configuration.GetSection(CrmOptions.Section));
        services.AddSingleton<LeadDeliveryRun>();
        services.AddHostedService<LeadDeliveryWorker>();
        return ProviderIn(configuration) switch
        {
            CrmProvider.StandIn when environment.IsProduction() =>
                throw new InvalidOperationException("Crm:Provider is StandIn, which never sends anything to HubSpot. It must not run in production."),
            CrmProvider.StandIn => services.AddStandIn(),
            _ => services.AddScoped<ICrmContacts, UnconnectedCrmContacts>().AddScoped<ICrmDeals, UnconnectedCrmDeals>()
        };
    }

    public static async Task MigrateCrmAsync(this IServiceProvider services, CancellationToken ct)
    {
        if (services.GetService<StandInCrmDbContext>() is { } standIn) await standIn.Database.MigrateAsync(ct);
    }

    private static CrmProvider ProviderIn(IConfiguration configuration) => configuration.GetSection(CrmOptions.Section).GetValue<CrmProvider>(nameof(CrmOptions.Provider));

    private static IServiceCollection AddStandIn(this IServiceCollection services)
    {
        services.AddDbContext<StandInCrmDbContext>((provider, options) =>
            options.UseModuleNpgsql<StandInCrmDbContext>(provider.GetRequiredService<IConfiguration>().GetConnectionString("Default")!, StandInCrmDbContext.Schema));
        return services.AddScoped<StandInCrmDatabase>().AddScoped<ICrmContacts, StandInCrmContacts>().AddScoped<ICrmDeals, StandInCrmDeals>();
    }
}
