using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.PublishUnit;

internal sealed class PublishUnitCommandHandler(IUnitStatusChanger statuses) : ICommandHandler<PublishUnitCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(PublishUnitCommand request, CancellationToken ct)
    {
        await statuses.ApplyAsync(request.Id, request.Version, unit => unit.Publish(), ct);
        return Response.Success(true);
    }
}
