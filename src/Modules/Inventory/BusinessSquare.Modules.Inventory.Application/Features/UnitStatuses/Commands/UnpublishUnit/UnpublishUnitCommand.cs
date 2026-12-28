using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.UnpublishUnit;

public sealed record UnpublishUnitCommand(Guid Id, uint Version) : ICommand<BaseResponse<bool>>;
