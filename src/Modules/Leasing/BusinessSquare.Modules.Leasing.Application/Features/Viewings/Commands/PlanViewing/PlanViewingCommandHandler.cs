using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanViewing;

internal sealed class PlanViewingCommandHandler(IViewingPlanner planner) : ICommandHandler<PlanViewingCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(PlanViewingCommand request, CancellationToken ct) =>
        Response.Created(await planner.PlanAsync(request.LeadId, request.StartsAt, request.EmployeeId, ct));
}
