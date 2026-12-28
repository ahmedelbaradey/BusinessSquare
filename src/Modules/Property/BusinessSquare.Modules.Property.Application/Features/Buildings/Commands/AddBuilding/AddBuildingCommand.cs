using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.AddBuilding;

public sealed record AddBuildingCommand(Guid PropertyId, string Code, string NameAr, string NameEn) : ICommand<BaseResponse<Guid>>;
