using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;

namespace BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.DeleteBuilding;

internal sealed class DeleteBuildingCommandHandler(IBuildingWriter buildings) : ICommandHandler<DeleteBuildingCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(DeleteBuildingCommand request, CancellationToken ct)
    {
        await buildings.DeleteAsync(request.PropertyId, request.BuildingId, ct);
        return Response.Success(true);
    }
}
