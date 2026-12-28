using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangePhysicalStatus;

internal sealed class ChangePhysicalStatusCommandHandler(IUnitStatusChanger statuses) : ICommandHandler<ChangePhysicalStatusCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(ChangePhysicalStatusCommand request, CancellationToken ct)
    {
        await statuses.ApplyAsync(request.Id, request.Version, unit => unit.ChangePhysicalStatus(request.Status), ct);
        return Response.Success(true);
    }
}
