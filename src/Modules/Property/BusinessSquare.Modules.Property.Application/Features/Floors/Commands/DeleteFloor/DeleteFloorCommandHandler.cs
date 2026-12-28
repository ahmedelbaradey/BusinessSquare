using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;

namespace BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.DeleteFloor;

internal sealed class DeleteFloorCommandHandler(IFloorWriter floors) : ICommandHandler<DeleteFloorCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(DeleteFloorCommand request, CancellationToken ct)
    {
        await floors.DeleteAsync(request.PropertyId, request.FloorId, ct);
        return Response.Success(true);
    }
}
