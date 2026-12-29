using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleViewing;

internal sealed class RescheduleViewingCommandHandler(IViewingPlanner planner) : ICommandHandler<RescheduleViewingCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(RescheduleViewingCommand request, CancellationToken ct)
    {
        await planner.RescheduleAsync(request.Id, request.StartsAt, request.EmployeeId, request.Version, ct);
        return Response.Success(true);
    }
}
