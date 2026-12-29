using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.BlockUnit;

internal sealed class BlockUnitCommandHandler(IUnitStatusChanger statuses, TimeProvider clock) : ICommandHandler<BlockUnitCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(BlockUnitCommand request, CancellationToken ct)
    {
        await statuses.ApplyAsync(request.Id, request.Version, unit => unit.Block(request.Reason, request.Until, clock.TodayInEgypt()), ct);
        return Response.Success(true);
    }
}
