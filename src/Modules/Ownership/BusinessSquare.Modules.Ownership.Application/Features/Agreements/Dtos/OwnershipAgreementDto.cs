using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;

public sealed record OwnershipAgreementDto(
    Guid Id, Guid OwnerId, LocalizedName OwnerName, AgreementType Type, string ReferenceNumber, DateOnly StartDate, DateOnly? EndDate,
    AgreementStatus Status, uint Version);
