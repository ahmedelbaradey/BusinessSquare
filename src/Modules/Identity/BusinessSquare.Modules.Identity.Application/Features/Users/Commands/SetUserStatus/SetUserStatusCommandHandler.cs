using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserStatus;

internal sealed class SetUserStatusCommandHandler(IUserStatusChanger statuses, ISessionTerminator sessions, ICurrentUserService currentUser)
    : ICommandHandler<SetUserStatusCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(SetUserStatusCommand request, CancellationToken ct)
    {
        if (request.Id == currentUser.UserId)
            throw new BusinessRuleException(UserErrorCodes.CannotChangeOwnStatus);

        await statuses.ChangeAsync(request.Id, request.Status, request.Reason, ct);
        if (request.Status == AccountStatus.Suspended)
            await sessions.TerminateAllAsync(request.Id, SessionTerminationReason.AdminTermination, exceptSessionId: null, ct);
        return Response.Success(true);
    }
}
