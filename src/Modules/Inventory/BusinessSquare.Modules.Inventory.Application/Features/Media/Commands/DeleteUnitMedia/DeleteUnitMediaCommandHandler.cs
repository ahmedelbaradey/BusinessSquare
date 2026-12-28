using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.DeleteUnitMedia;

internal sealed class DeleteUnitMediaCommandHandler(IUnitMediaWriter media) : ICommandHandler<DeleteUnitMediaCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(DeleteUnitMediaCommand request, CancellationToken ct)
    {
        await media.DeleteAsync(request.UnitId, request.MediaId, ct);
        return Response.Success(true);
    }
}
