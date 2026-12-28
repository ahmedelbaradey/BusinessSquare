using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;

namespace BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.AddBuilding;

internal sealed class AddBuildingCommandHandler(IBuildingWriter buildings) : ICommandHandler<AddBuildingCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(AddBuildingCommand request, CancellationToken ct) =>
        Response.Created(await buildings.AddAsync(request, ct));
}
