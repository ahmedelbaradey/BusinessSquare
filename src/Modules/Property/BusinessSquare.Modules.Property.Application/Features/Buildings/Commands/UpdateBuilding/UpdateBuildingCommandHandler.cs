using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;

namespace BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.UpdateBuilding;

internal sealed class UpdateBuildingCommandHandler(IBuildingWriter buildings) : ICommandHandler<UpdateBuildingCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(UpdateBuildingCommand request, CancellationToken ct)
    {
        await buildings.UpdateAsync(request, ct);
        return Response.Success(true);
    }
}
