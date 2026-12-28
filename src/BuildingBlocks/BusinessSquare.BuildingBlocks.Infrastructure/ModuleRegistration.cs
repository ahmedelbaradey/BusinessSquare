using System.Reflection;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Application.Errors;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.BuildingBlocks.Infrastructure.Storage;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.BuildingBlocks.Infrastructure;

public static class ModuleRegistration
{
    /// <summary>Shared technical services. Call once, before any module.</summary>
    public static IServiceCollection AddBuildingBlocks(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<AccessScope>();
        services.AddScoped<IAccessScope>(provider => provider.GetRequiredService<AccessScope>());
        services.AddScoped<AuditInterceptor>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        // In this order: the first one wraps the others, and each module's unit of work.
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ErrorHandlingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        return services;
    }

    /// <summary>Registers a module's handlers, validators and controllers.</summary>
    public static IServiceCollection AddModule(this IServiceCollection services, Assembly application, Assembly api)
    {
        services.AddMediatR(options => options.RegisterServicesFromAssembly(application));
        services.AddValidatorsFromAssembly(application, includeInternalTypes: true);
        services.AddControllers().AddApplicationPart(api);
        return services;
    }
}
