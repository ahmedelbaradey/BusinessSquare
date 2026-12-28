using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.EndOwnership;

public sealed record EndOwnershipCommand(Guid PropertyId, Guid OwnershipId, DateOnly LastDay, uint Version) : ICommand<BaseResponse<bool>>;
