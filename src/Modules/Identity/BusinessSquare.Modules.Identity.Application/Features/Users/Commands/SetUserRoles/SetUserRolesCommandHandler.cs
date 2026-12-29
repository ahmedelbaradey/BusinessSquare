using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;

internal sealed class SetUserRolesCommandHandler(
    IUserRoleAssigner userRoles, IOrganizationRoleAssigner organizationRoles, IOrganizationDirectory organizations, ISessionTerminator sessions)
    : ICommandHandler<SetUserRolesCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(SetUserRolesCommand request, CancellationToken ct)
    {
        await organizations.EnsureActiveAsync(request.OrganizationRoles.Select(x => x.OrganizationId), ct);
        await userRoles.SetAsync(request.Id, request.Roles, ct);
        await organizationRoles.SetAsync(request.Id, request.OrganizationRoles, ct);
        // Tokens carry the old roles until they expire. A demoted super admin could use that time to restore their own rights.
        await sessions.TerminateAllAsync(request.Id, SessionTerminationReason.SecurityRevocation, exceptSessionId: null, ct);
        return Response.Success(true);
    }
}
