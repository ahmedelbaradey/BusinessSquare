using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;

public sealed record CreateUnitCommand(Guid FloorId, string Code, UnitDetails Details) : ICommand<BaseResponse<Guid>>;
