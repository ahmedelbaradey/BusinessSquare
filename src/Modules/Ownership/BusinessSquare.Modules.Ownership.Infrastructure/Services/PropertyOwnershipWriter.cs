using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.AssignOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.EndOwnership;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Services;

internal sealed class PropertyOwnershipWriter(
    PropertyOwnershipRepository repository, OwnerRepository owners, OwnedPropertyLookup properties) : IPropertyOwnershipWriter
{
    public async Task<Guid> AssignAsync(AssignOwnershipCommand command, CancellationToken ct)
    {
        await repository.LockPropertyAsync(command.PropertyId, ct);
        var property = await properties.FindAsync(command.PropertyId, ct);
        var owner = await owners.FindAsync(command.OwnerId, ct) ?? throw new NotFoundException(OwnerErrorCodes.NotFound);
        var ownership = PropertyOwnership.Assign(property.Id, property.OperatorOrganizationId, owner.Id, command.SharePercentage,
            command.EffectiveFrom, command.EffectiveTo, await repository.FindForPropertyAsync(property.Id, ct));
        repository.Add(ownership);
        return ownership.Id;
    }

    public async Task EndAsync(EndOwnershipCommand command, CancellationToken ct)
    {
        var ownership = await repository.FindAsync(command.PropertyId, command.OwnershipId, ct) ?? throw new NotFoundException(OwnershipErrorCodes.NotFound);
        repository.ExpectVersion(ownership, command.Version);
        ownership.End(command.LastDay);
    }
}
