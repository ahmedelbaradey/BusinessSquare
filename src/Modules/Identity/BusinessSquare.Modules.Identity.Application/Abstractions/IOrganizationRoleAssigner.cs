using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IOrganizationRoleAssigner
{
    /// <summary>Replaces every role the user holds in a company or branch.</summary>
    Task SetAsync(Guid userId, IReadOnlyCollection<RolesInOrganization> organizationRoles, CancellationToken ct);
}
