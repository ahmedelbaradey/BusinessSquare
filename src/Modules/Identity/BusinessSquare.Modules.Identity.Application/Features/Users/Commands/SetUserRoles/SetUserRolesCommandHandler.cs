using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;

internal sealed class SetUserRolesCommandHandler(IUserRoleAssigner userRoles) : ICommandHandler<SetUserRolesCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(SetUserRolesCommand request, CancellationToken ct)
    {
        await userRoles.SetAsync(request.Id, request.Roles, ct);
        return Response.Success(true);
    }
}
