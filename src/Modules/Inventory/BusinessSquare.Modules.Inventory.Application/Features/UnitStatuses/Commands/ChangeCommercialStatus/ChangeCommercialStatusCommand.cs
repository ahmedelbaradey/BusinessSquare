using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeCommercialStatus;

public sealed record ChangeCommercialStatusCommand(Guid Id, CommercialStatus Status, uint Version) : ICommand<BaseResponse<bool>>;
