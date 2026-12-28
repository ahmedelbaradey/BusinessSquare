using System.Net;
using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Api.Middleware;

/// <summary>Answers every failure with the response envelope, including the framework's empty 401, 403 and 404 responses.</summary>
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
            await WriteAsync(context, errors.Describe(exception, context));
            return;
        }

        if (context.Response is { HasStarted: false, ContentLength: null, ContentType: null })
        {
            BaseResponse<object>? response = context.Response.StatusCode switch
            {
                401 => errors.Fail(HttpStatusCode.Unauthorized, "auth.required"),
                403 => errors.Fail(HttpStatusCode.Forbidden, "common.forbidden"),
                404 => errors.Fail(HttpStatusCode.NotFound, "common.not_found"),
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
