using System.Net;
using System.Threading.RateLimiting;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Api.Controllers;
using BusinessSquare.Shared.Resources;
using Microsoft.Extensions.Localization;

namespace BusinessSquare.Api.Setup;

/// <summary>Slows down password guessing.</summary>
internal static class RateLimitingSetup
{
    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(AuthenticationController.RateLimitPolicy, context =>
            {
                var limit = context.RequestServices.GetRequiredService<IConfiguration>().GetValue("RateLimits:AuthPerMinute", 10);
                return RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = limit, Window = TimeSpan.FromMinutes(1) });
            });
            options.OnRejected = async (context, ct) =>
            {
                var localizer = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResources>>();
                await context.HttpContext.Response.WriteAsJsonAsync(BuildingBlocks.Application.Response.Failure<object>(
                    HttpStatusCode.TooManyRequests, CommonErrorCodes.TooManyRequests, localizer[CommonErrorCodes.TooManyRequests]), ct);
            };
        });
        return services;
    }
}
