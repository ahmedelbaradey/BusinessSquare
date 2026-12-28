using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.UpdateUnit;

internal sealed class UpdateUnitCommandHandler(IUnitWriter units) : ICommandHandler<UpdateUnitCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(UpdateUnitCommand request, CancellationToken ct)
    {
        await units.UpdateAsync(request, ct);
        return Response.Success(true);
    }
}
