using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.UnpublishUnit;

internal sealed class UnpublishUnitCommandHandler(IUnitStatusChanger statuses) : ICommandHandler<UnpublishUnitCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(UnpublishUnitCommand request, CancellationToken ct)
    {
        await statuses.ApplyAsync(request.Id, request.Version, unit => unit.Unpublish(), ct);
        return Response.Success(true);
    }
}
