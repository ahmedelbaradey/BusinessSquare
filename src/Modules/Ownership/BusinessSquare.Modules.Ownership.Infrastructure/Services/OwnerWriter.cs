using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.CreateOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.UpdateOwner;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Repositories;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Services;

internal sealed class OwnerWriter(OwnerRepository repository, IOrganizationDirectory organizations) : IOwnerWriter
{
    public async Task<Guid> CreateAsync(CreateOwnerCommand command, CancellationToken ct)
    {
        // The directory only knows organizations inside the caller's scope, so this is the access check too.
        if (!await organizations.IsActiveAsync(command.OrganizationId, ct)) throw new NotFoundException(OrganizationErrorCodes.NotFound);
        var owner = Owner.Create(command.OrganizationId, command.Details);
        repository.Add(owner);
        return owner.Id;
    }

    public async Task UpdateAsync(UpdateOwnerCommand command, CancellationToken ct)
    {
        var owner = await repository.FindAsync(command.Id, ct) ?? throw new NotFoundException(OwnerErrorCodes.NotFound);
        repository.ExpectVersion(owner, command.Version);
        owner.Update(command.Details);
    }
}
