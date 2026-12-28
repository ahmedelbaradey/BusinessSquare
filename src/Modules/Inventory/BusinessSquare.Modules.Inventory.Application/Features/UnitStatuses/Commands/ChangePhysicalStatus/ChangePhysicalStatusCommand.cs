using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangePhysicalStatus;

public sealed record ChangePhysicalStatusCommand(Guid Id, PhysicalStatus Status, uint Version) : ICommand<BaseResponse<bool>>;
