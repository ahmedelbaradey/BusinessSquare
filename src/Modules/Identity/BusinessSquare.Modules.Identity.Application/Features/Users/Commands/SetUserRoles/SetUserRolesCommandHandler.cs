using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;

internal sealed class SetUserRolesCommandHandler(IUserRoleAssigner userRoles, ISessionTerminator sessions) : ICommandHandler<SetUserRolesCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(SetUserRolesCommand request, CancellationToken ct)
    {
        await userRoles.SetAsync(request.Id, request.Roles, ct);
        // Tokens carry the old roles until they expire. A demoted super admin could use that time to restore their own rights.
        await sessions.TerminateAllAsync(request.Id, SessionTerminationReason.SecurityRevocation, exceptSessionId: null, ct);
        return Response.Success(true);
    }
}
