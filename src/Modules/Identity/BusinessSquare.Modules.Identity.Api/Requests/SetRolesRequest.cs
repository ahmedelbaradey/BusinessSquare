using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

namespace BusinessSquare.Modules.Identity.Api.Requests;

public sealed record SetRolesRequest(IReadOnlyList<string> Roles, IReadOnlyList<RolesInOrganization> OrganizationRoles);
