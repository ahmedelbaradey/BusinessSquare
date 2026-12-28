using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.AssignOwnership;

public sealed record AssignOwnershipCommand(Guid PropertyId, Guid OwnerId, decimal SharePercentage, DateOnly EffectiveFrom, DateOnly? EffectiveTo)
    : ICommand<BaseResponse<Guid>>;
