using BusinessSquare.Modules.Tenancy.Domain;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;

public sealed record TenantMemberDto(Guid UserId, TenantMemberRole Role);
