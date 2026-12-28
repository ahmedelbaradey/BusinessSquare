using System.Net;
using BusinessSquare.BuildingBlocks.Application.Errors;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Api.Errors;

/// <summary>Requests the web server could not read.</summary>
internal sealed class RequestErrorTranslator : IErrorTranslator
{
    public ErrorDescription? Translate(Exception exception) => exception switch
    {
        BadHttpRequestException { StatusCode: StatusCodes.Status413PayloadTooLarge } =>
            new ErrorDescription(HttpStatusCode.RequestEntityTooLarge, CommonErrorCodes.RequestTooLarge),
        BadHttpRequestException => new ErrorDescription(HttpStatusCode.BadRequest, CommonErrorCodes.InvalidRequest),
        _ => null
    };
}
