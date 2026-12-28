using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeAvailability;

public sealed record ChangeAvailabilityCommand(Guid Id, AvailabilityStatus Status, uint Version) : ICommand<BaseResponse<bool>>;
