using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.BlockUnit;

public sealed record BlockUnitCommand(Guid Id, string Reason, DateOnly Until, uint Version) : ICommand<BaseResponse<bool>>;
