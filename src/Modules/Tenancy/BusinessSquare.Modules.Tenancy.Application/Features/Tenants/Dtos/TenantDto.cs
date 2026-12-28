using BusinessSquare.Modules.Tenancy.Domain;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;

public sealed record TenantDto(Guid Id, string NameAr, string NameEn, TenantStatus Status, Guid ServicingOrganizationId, string? ContactEmail, string? ContactPhone);
