using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;

namespace BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.UpdateFloor;

internal sealed class UpdateFloorCommandHandler(IFloorWriter floors) : ICommandHandler<UpdateFloorCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(UpdateFloorCommand request, CancellationToken ct)
    {
        await floors.UpdateAsync(request, ct);
        return Response.Success(true);
    }
}
