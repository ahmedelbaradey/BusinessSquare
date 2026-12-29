using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Common;

/// <summary>Everything a user may do: roles that belong to no organization, and roles held in companies and branches.</summary>
public interface IRoleSelection
{
    IReadOnlyList<string> Roles { get; }
    IReadOnlyList<RolesInOrganization> OrganizationRoles { get; }
}
