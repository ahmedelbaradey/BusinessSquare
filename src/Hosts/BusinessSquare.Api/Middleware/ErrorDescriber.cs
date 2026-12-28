using System.Net;
using System.Text.Json;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Shared.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;
using Envelope = BusinessSquare.BuildingBlocks.Application.Response;

namespace BusinessSquare.Api.Middleware;

/// <summary>
/// Turns an exception into the response the client gets, with a localized message.
/// Unexpected errors are logged in full but never described to the client.
/// </summary>
internal sealed class ErrorDescriber(IStringLocalizer<SharedResources> localizer, ILogger<ErrorDescriber> logger)
{
    public BaseResponse<object> Describe(Exception exception, HttpContext context)
    {
        switch (exception)
        {
            case ValidationException validation:
                return Fail(HttpStatusCode.UnprocessableEntity, "common.validation_failed") with
                {
                    Errors = validation.Errors.Select(x => new FieldError(ToCamelCase(x.PropertyName), x.ErrorMessage)).ToList()
                };
            case NotFoundException e: return Fail(HttpStatusCode.NotFound, e.Code);
            case ForbiddenException e: return Fail(HttpStatusCode.Forbidden, e.Code);
            case ConflictException e: return Fail(HttpStatusCode.Conflict, e.Code, e.Args);
            case BusinessRuleException e: return Fail(HttpStatusCode.UnprocessableEntity, e.Code, e.Args);
            case FailedResponseException e: return Fail((HttpStatusCode)e.StatusCode, e.Code);
            case BadHttpRequestException: return Fail(HttpStatusCode.BadRequest, "common.invalid_request");
            default:
                logger.LogError(exception, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
                return Fail(HttpStatusCode.InternalServerError, "common.server_error");
        }
    }

    public BaseResponse<object> Fail(HttpStatusCode status, string code, params object[] args) =>
        Envelope.Failure<object>(status, code, localizer[code, args]);

    private static string ToCamelCase(string path) => string.Join('.', path.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
