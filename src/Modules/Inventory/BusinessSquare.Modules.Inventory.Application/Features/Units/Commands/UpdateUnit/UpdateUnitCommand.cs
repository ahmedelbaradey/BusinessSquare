using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.UpdateUnit;

public sealed record UpdateUnitCommand(Guid Id, Guid FloorId, UnitDetails Details, uint Version) : ICommand<BaseResponse<bool>>;
