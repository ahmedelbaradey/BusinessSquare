using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Dtos;

/// <param name="NeedsOrganization">Whether the role is held in a company or branch.</param>
public sealed record RoleDto(Guid Id, string Name, bool IsSystem, bool NeedsOrganization, IReadOnlyList<string> Permissions);
