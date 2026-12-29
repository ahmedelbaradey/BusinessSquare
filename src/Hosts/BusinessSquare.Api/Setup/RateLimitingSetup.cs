using System.Net;
using System.Threading.RateLimiting;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Api.Controllers;
using BusinessSquare.Modules.Leasing.Api.Controllers;
using BusinessSquare.Shared.Resources;
using Microsoft.Extensions.Localization;

namespace BusinessSquare.Api.Setup;

/// <summary>Slows down password guessing and floods of made-up viewing requests. Counted per client address.</summary>
internal static class RateLimitingSetup
{
    public static IServiceCollection AddRequestLimits(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(AuthenticationController.RateLimitPolicy, context => PerMinute(context, "RateLimits:AuthPerMinute", 10));
            options.AddPolicy(ViewingRequestsController.RateLimitPolicy, context => PerMinute(context, "RateLimits:VisitorRequestsPerMinute", 10));
            options.OnRejected = async (context, ct) =>
            {
                var localizer = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResources>>();
                await context.HttpContext.Response.WriteAsJsonAsync(BuildingBlocks.Application.Response.Failure<object>(
                    HttpStatusCode.TooManyRequests, CommonErrorCodes.TooManyRequests, localizer[CommonErrorCodes.TooManyRequests]), ct);
            };
        });
        return services;
    }

    private static RateLimitPartition<string> PerMinute(HttpContext context, string setting, int otherwise)
    {
        var limit = context.RequestServices.GetRequiredService<IConfiguration>().GetValue(setting, otherwise);
        return RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = limit, Window = TimeSpan.FromMinutes(1) });
    }
}
