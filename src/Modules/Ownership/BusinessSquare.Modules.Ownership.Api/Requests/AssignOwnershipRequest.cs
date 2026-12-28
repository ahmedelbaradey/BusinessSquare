namespace BusinessSquare.Modules.Ownership.Api.Requests;

public sealed record AssignOwnershipRequest(Guid OwnerId, decimal SharePercentage, DateOnly EffectiveFrom, DateOnly? EffectiveTo);
