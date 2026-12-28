using System.Net;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Shared.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace BusinessSquare.Api.Setup;

/// <summary>Gives requests that cannot be read the same envelope as every other error.</summary>
internal static class MalformedRequestSetup
{
    public static IServiceCollection AddMalformedRequestResponses(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = context =>
        {
            var localizer = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResources>>();
            var errors = context.ModelState.Where(x => x.Value?.Errors.Count > 0)
                .Select(x => new FieldError(x.Key, localizer["common.invalid_request"])).ToList();
            return new BadRequestObjectResult(BuildingBlocks.Application.Response.Failure<object>(
                HttpStatusCode.BadRequest, "common.invalid_request", localizer["common.invalid_request"], errors));
        });
        return services;
    }
}
