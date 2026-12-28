using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.DeleteUnit;

internal sealed class DeleteUnitCommandHandler(IUnitWriter units) : ICommandHandler<DeleteUnitCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(DeleteUnitCommand request, CancellationToken ct)
    {
        await units.DeleteAsync(request.Id, ct);
        return Response.Success(true);
    }
}
