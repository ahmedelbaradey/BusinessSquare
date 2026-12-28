using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.DeleteRole;

internal sealed class DeleteRoleCommandHandler(IRoleWriter roles) : ICommandHandler<DeleteRoleCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(DeleteRoleCommand request, CancellationToken ct)
    {
        await roles.DeleteAsync(request.Id, ct);
        return Response.Success(true);
    }
}
