using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeCommercialStatus;

internal sealed class ChangeCommercialStatusCommandHandler(IUnitStatusChanger statuses) : ICommandHandler<ChangeCommercialStatusCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(ChangeCommercialStatusCommand request, CancellationToken ct)
    {
        await statuses.ApplyAsync(request.Id, request.Version, unit => unit.ChangeCommercialStatus(request.Status), ct);
        return Response.Success(true);
    }
}
