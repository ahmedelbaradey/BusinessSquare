using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanMyViewing;

internal sealed class PlanMyViewingCommandHandler(IViewingPlanner planner, ICurrentUserService currentUser) : ICommandHandler<PlanMyViewingCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(PlanMyViewingCommand request, CancellationToken ct) =>
        Response.Created(await planner.PlanOwnAsync(request.LeadId, request.StartsAt, currentUser.UserId ?? Guid.Empty, ct));
}
