using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;

namespace BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.AddFloor;

internal sealed class AddFloorCommandHandler(IFloorWriter floors) : ICommandHandler<AddFloorCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(AddFloorCommand request, CancellationToken ct) =>
        Response.Created(await floors.AddAsync(request, ct));
}
