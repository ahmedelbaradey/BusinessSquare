using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.SetRolePermissions;

internal sealed class SetRolePermissionsCommandHandler(IRoleWriter roles) : ICommandHandler<SetRolePermissionsCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(SetRolePermissionsCommand request, CancellationToken ct)
    {
        await roles.SetPermissionsAsync(request.Id, request.Permissions, ct);
        return Response.Success(true);
    }
}
