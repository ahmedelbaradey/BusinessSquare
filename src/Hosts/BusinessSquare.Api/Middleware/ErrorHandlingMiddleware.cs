using System.Net;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Application.Errors;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Api.Middleware;

/// <summary>
/// Failures outside the application layer: requests that never reach a handler, and the framework's empty responses such as 401 and 404.
/// Failures inside it are answered by ErrorHandlingBehavior.
/// </summary>
internal sealed class ErrorHandlingMiddleware(RequestDelegate next, ErrorDescriber errors)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            return;
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            await WriteAsync(context, errors.Describe(exception, $"{context.Request.Method} {context.Request.Path}"));
            return;
        }

        if (context.Response is { HasStarted: false, ContentLength: null, ContentType: null })
        {
            BaseResponse<object>? response = context.Response.StatusCode switch
            {
                401 => errors.Fail(HttpStatusCode.Unauthorized, AuthErrorCodes.Required),
                403 => errors.Fail(HttpStatusCode.Forbidden, CommonErrorCodes.Forbidden),
                404 => errors.Fail(HttpStatusCode.NotFound, CommonErrorCodes.NotFound),
                405 => errors.Fail(HttpStatusCode.MethodNotAllowed, CommonErrorCodes.MethodNotAllowed),
                413 => errors.Fail(HttpStatusCode.RequestEntityTooLarge, CommonErrorCodes.RequestTooLarge),
                415 => errors.Fail(HttpStatusCode.UnsupportedMediaType, CommonErrorCodes.UnsupportedMediaType),
                _ => null
            };
            if (response is not null) await WriteAsync(context, response);
        }
    }

    private static Task WriteAsync(HttpContext context, BaseResponse<object> response)
    {
        context.Response.StatusCode = response.StatusCode;
        return context.Response.WriteAsJsonAsync(response, context.RequestAborted);
    }
}
