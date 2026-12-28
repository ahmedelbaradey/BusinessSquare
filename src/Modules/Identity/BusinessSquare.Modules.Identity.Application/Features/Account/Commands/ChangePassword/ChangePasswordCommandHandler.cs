using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Features.Account.Commands.ChangePassword;

internal sealed class ChangePasswordCommandHandler(IPasswordService passwords, ISessionTerminator sessions, ICurrentUserService currentUser)
    : ICommandHandler<ChangePasswordCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        var userId = currentUser.RequireUserId();
        await passwords.ChangeAsync(userId, request.CurrentPassword, request.NewPassword, ct);
        await sessions.TerminateAllAsync(userId, SessionTerminationReason.PasswordChanged, currentUser.RequireSessionId(), ct);
        return Response.Success(true);
    }
}
