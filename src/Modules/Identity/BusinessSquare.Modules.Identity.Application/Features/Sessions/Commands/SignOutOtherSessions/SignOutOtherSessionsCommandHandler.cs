using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Features.Sessions.Commands.SignOutOtherSessions;

internal sealed class SignOutOtherSessionsCommandHandler(ISessionTerminator sessions, ICurrentUserService currentUser)
    : ICommandHandler<SignOutOtherSessionsCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(SignOutOtherSessionsCommand request, CancellationToken ct)
    {
        await sessions.TerminateAllAsync(currentUser.RequireUserId(), SessionTerminationReason.SecurityRevocation, currentUser.RequireSessionId(), ct);
        return Response.Success(true);
    }
}
