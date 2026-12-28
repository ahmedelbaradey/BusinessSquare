using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.UpdateFloor;

public sealed record UpdateFloorCommand(Guid PropertyId, Guid FloorId, decimal? GrossAreaSqm, uint Version) : ICommand<BaseResponse<bool>>;
