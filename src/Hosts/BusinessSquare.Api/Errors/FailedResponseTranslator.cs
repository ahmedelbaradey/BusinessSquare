using System.Net;
using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Api.Errors;

/// <summary>Failures a handler returned instead of throwing, so that its work was kept.</summary>
internal sealed class FailedResponseTranslator : IErrorTranslator
{
    public ErrorDescription? Translate(Exception exception) =>
        exception is FailedResponseException e ? new ErrorDescription((HttpStatusCode)e.StatusCode, e.Code) : null;
}
