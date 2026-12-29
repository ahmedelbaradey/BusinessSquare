namespace BusinessSquare.Modules.Ownership.Domain;

/// <param name="PlaceId">The property, building, floor or unit that is covered.</param>
public sealed record AgreementTerms(
    Guid OwnerId, AgreementType Type, AgreementCoverage Coverage, Guid PlaceId, string ReferenceNumber, DateOnly StartDate, DateOnly? EndDate);
