using BusinessSquare.Modules.Ownership.Domain;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Dtos;

public sealed record OwnerDto(
    Guid Id, OwnerType Type, string NameAr, string NameEn, string? IdentificationNumber, string? Email, string? Phone,
    Guid RegisteredByOrganizationId, uint Version);
