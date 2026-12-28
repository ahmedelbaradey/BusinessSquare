using System.Net;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Shared.Resources;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace BusinessSquare.Api.Setup;

/// <summary>Gives requests that cannot be read the same envelope as every other error.</summary>
internal static class MalformedRequestSetup
{
    public static IServiceCollection AddMalformedRequestResponses(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressMapClientErrors = true; // the error handling middleware writes these
            options.InvalidModelStateResponseFactory = Describe;
        });
        return services;
    }

    private static ObjectResult Describe(ActionContext context)
    {
        var localizer = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResources>>();
        if (IsTooLarge(context.HttpContext))
            return Fail(HttpStatusCode.RequestEntityTooLarge, CommonErrorCodes.RequestTooLarge, []);

        var fields = context.ModelState.Where(x => x.Value?.Errors.Count > 0)
            .Select(x => new FieldError(x.Key, ValidationErrorCodes.InvalidValue, localizer[ValidationErrorCodes.InvalidValue])).ToList();
        return Fail(HttpStatusCode.BadRequest, CommonErrorCodes.InvalidRequest, fields);

        ObjectResult Fail(HttpStatusCode status, string code, IReadOnlyList<FieldError> errors) =>
            new(BuildingBlocks.Application.Response.Failure<object>(status, code, localizer[code], errors)) { StatusCode = (int)status };
    }

    /// <summary>MVC reports an oversized upload as an unreadable form, so the size is compared again here.</summary>
    private static bool IsTooLarge(HttpContext context) =>
        context.Request.ContentLength > context.Features.Get<IHttpMaxRequestBodySizeFeature>()?.MaxRequestBodySize;
}
