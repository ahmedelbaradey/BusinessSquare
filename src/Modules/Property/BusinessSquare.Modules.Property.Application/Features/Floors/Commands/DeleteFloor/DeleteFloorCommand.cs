using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.DeleteFloor;

public sealed record DeleteFloorCommand(Guid PropertyId, Guid FloorId) : ICommand<BaseResponse<bool>>;
