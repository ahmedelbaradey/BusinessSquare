using BusinessSquare.Modules.Organizations.Domain;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Dtos;

public sealed record OrganizationDto(
    Guid Id, string Code, string NameAr, string NameEn, OrganizationType Type, Guid? ParentOrganizationId,
    string? CommercialRegistrationNumber, string? TaxNumber, bool IsActive, uint Version);
