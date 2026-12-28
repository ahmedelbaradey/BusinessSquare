using BusinessSquare.Modules.Tenancy.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;

public sealed record TenantDetailsDto(
    Guid Id, string NameAr, string NameEn, TenantStatus Status, Guid ServicingOrganizationId, LocalizedName? ServicingOrganizationName, string? CommercialRegistrationNumber,
    string? TaxNumber, string? ContactEmail, string? ContactPhone, IReadOnlyList<TenantMemberDto> Members, uint Version);
