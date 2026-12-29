using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;

/// <param name="Place">What is covered inside the property. Null when that is the whole property, or no longer exists.</param>
public sealed record OwnershipAgreementDto(
    Guid Id, Guid PropertyId, LocalizedName? PropertyName, Guid OwnerId, LocalizedName OwnerName, AgreementType Type,
    AgreementCoverage Coverage, Guid PlaceId, AgreementPlaceDto? Place, string ReferenceNumber, DateOnly StartDate, DateOnly? EndDate,
    AgreementStatus Status, uint Version);
