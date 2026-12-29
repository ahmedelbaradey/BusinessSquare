using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;

public sealed record SetUserRolesCommand(Guid Id, IReadOnlyList<string> Roles, IReadOnlyList<RolesInOrganization> OrganizationRoles)
    : IRoleSelection, ICommand<BaseResponse<bool>>;
