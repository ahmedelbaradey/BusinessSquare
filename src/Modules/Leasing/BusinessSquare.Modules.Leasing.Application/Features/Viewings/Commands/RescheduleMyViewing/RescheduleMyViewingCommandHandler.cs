using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleMyViewing;

internal sealed class RescheduleMyViewingCommandHandler(IViewingPlanner planner, ICurrentUserService currentUser) : ICommandHandler<RescheduleMyViewingCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(RescheduleMyViewingCommand request, CancellationToken ct)
    {
        await planner.RescheduleOwnAsync(request.Id, request.StartsAt, currentUser.UserId ?? Guid.Empty, request.Version, ct);
        return Response.Success(true);
    }
}
