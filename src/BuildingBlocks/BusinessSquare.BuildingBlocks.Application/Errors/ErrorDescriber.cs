using System.Net;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Shared.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace BusinessSquare.BuildingBlocks.Application.Errors;

/// <summary>
/// Turns an exception into the response the client gets, with a message in their language.
/// Whatever no translator recognizes is logged in full, but never described to the client.
/// </summary>
public sealed class ErrorDescriber(
    IEnumerable<IErrorTranslator> translators, IStringLocalizer<SharedResources> localizer, ILogger<ErrorDescriber> logger)
{
    public BaseResponse<object> Describe(Exception exception, string operation)
    {
        var description = translators.Select(x => x.Translate(exception)).FirstOrDefault(x => x is not null)
            ?? new ErrorDescription(HttpStatusCode.InternalServerError, CommonErrorCodes.ServerError, NeedsAttention: true);

        if (description.NeedsAttention)
            logger.LogError(exception, "{Operation} failed with {Code}", operation, description.Code);

        return Fail(description.Status, description.Code, description.Args) with { Errors = description.Fields };
    }

    public BaseResponse<object> Fail(HttpStatusCode status, string code, params object[] args) =>
        Response.Failure<object>(status, code, localizer[code, args]);
}
