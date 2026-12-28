using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.DeleteBuilding;

public sealed record DeleteBuildingCommand(Guid PropertyId, Guid BuildingId) : ICommand<BaseResponse<bool>>;
