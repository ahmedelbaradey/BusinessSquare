using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.UpdateUser;

internal sealed class UpdateUserCommandHandler(IUserProfileEditor profiles) : ICommandHandler<UpdateUserCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        await profiles.UpdateAsync(request, ct);
        return Response.Success(true);
    }
}
