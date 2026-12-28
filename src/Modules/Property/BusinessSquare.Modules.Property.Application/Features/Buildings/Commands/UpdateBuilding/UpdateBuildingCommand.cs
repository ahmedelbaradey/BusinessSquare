using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.UpdateBuilding;

public sealed record UpdateBuildingCommand(Guid PropertyId, Guid BuildingId, string NameAr, string NameEn, uint Version) : ICommand<BaseResponse<bool>>;
