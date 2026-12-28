using System.Net;
using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.BuildingBlocks.Application.Errors;

/// <summary>Failures the application raises on purpose: business rules, conflicts, missing records and missing rights.</summary>
public sealed class ApplicationErrorTranslator : IErrorTranslator
{
    public ErrorDescription? Translate(Exception exception) => exception switch
    {
        BusinessRuleException e => Describe(HttpStatusCode.UnprocessableEntity, e),
        NotFoundException e => Describe(HttpStatusCode.NotFound, e),
        ConflictException e => Describe(HttpStatusCode.Conflict, e),
        ForbiddenException e => Describe(HttpStatusCode.Forbidden, e),
        ServiceUnavailableException e => Describe(HttpStatusCode.ServiceUnavailable, e) with { NeedsAttention = true },
        _ => null
    };

    private static ErrorDescription Describe(HttpStatusCode status, AppException e) => new(status, e.Code) { Args = e.Args };
}
