using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Dtos;

public sealed record PropertyOwnershipDto(
    Guid Id, Guid OwnerId, LocalizedName OwnerName, decimal SharePercentage, DateOnly EffectiveFrom, DateOnly? EffectiveTo, uint Version);
