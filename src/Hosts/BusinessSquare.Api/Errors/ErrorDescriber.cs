using System.Net;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Shared.Resources;
using Microsoft.Extensions.Localization;
using Envelope = BusinessSquare.BuildingBlocks.Application.Response;

namespace BusinessSquare.Api.Errors;

/// <summary>
/// Turns an exception into the response the client gets, with a message in their language.
/// Whatever no translator recognizes is logged in full, but never described to the client.
/// </summary>
internal sealed class ErrorDescriber(
    IEnumerable<IErrorTranslator> translators, IStringLocalizer<SharedResources> localizer, ILogger<ErrorDescriber> logger)
{
    public BaseResponse<object> Describe(Exception exception, HttpContext context)
    {
        var description = translators.Select(x => x.Translate(exception)).FirstOrDefault(x => x is not null)
            ?? new ErrorDescription(HttpStatusCode.InternalServerError, CommonErrorCodes.ServerError, NeedsAttention: true);

        if (description.NeedsAttention)
            logger.LogError(exception, "{Method} {Path} failed with {Code}", context.Request.Method, context.Request.Path, description.Code);

        return Fail(description.Status, description.Code, description.Args) with { Errors = description.Fields };
    }

    public BaseResponse<object> Fail(HttpStatusCode status, string code, params object[] args) =>
        Envelope.Failure<object>(status, code, localizer[code, args]);
}
