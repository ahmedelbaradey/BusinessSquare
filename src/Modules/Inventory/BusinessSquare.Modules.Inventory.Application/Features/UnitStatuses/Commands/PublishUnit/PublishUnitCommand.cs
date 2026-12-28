using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.PublishUnit;

public sealed record PublishUnitCommand(Guid Id, uint Version) : ICommand<BaseResponse<bool>>;
