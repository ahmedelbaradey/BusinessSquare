using BusinessSquare.Modules.Ownership.Domain;

namespace BusinessSquare.Modules.Ownership.Api.Requests;

/// <param name="PlaceId">The building, floor or unit that is covered. Left out when the agreement covers the whole property.</param>
public sealed record DraftAgreementRequest(
    Guid OwnerId, AgreementType Type, AgreementCoverage Coverage, Guid? PlaceId, string ReferenceNumber, DateOnly StartDate, DateOnly? EndDate);
