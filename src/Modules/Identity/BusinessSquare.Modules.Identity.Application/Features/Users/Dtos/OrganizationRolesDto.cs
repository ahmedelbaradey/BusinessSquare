using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

/// <summary>The roles somebody holds in one company or branch.</summary>
public sealed record OrganizationRolesDto(Guid OrganizationId, LocalizedName? OrganizationName, IReadOnlyList<string> Roles);
