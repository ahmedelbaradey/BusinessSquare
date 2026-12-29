using BusinessSquare.Modules.Tenancy.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Dtos;

public sealed record TenantMemberDto(Guid UserId, TenantMemberRole Role, UserProfile? Profile);
