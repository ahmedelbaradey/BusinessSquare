using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.DeleteUnit;

public sealed record DeleteUnitCommand(Guid Id) : ICommand<BaseResponse<bool>>;
