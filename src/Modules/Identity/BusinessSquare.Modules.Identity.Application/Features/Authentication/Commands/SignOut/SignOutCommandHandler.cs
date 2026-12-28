using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignOut;

internal sealed class SignOutCommandHandler(ISessionTerminator sessions, ICurrentUserService currentUser) : ICommandHandler<SignOutCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(SignOutCommand request, CancellationToken ct)
    {
        await sessions.TerminateAsync(currentUser.RequireSessionId(), SessionTerminationReason.UserLogout, ct);
        return Response.Success(true);
    }
}
