using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.AddFloor;

public sealed record AddFloorCommand(Guid PropertyId, Guid BuildingId, int Number, decimal? GrossAreaSqm) : ICommand<BaseResponse<Guid>>;
