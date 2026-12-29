using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.ChangeAgreementStatus;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Services;

internal sealed class AgreementWriter(
    AgreementRepository repository, PropertyOwnershipRepository ownerships, OwnerRepository owners, OwnedPropertyLookup properties, AgreementPlaces places) : IAgreementWriter
{
    public async Task<Guid> DraftAsync(DraftAgreementCommand command, CancellationToken ct)
    {
        // The lock the other modules take before deleting a part of the property.
        await ownerships.LockPropertyAsync(command.PropertyId, ct);
        var property = await properties.FindAsync(command.PropertyId, ct);
        if (command.Coverage != AgreementCoverage.Property) await EnsurePartiesExistAsync(command, ct);
        var terms = new AgreementTerms(command.OwnerId, command.Type, command.Coverage, command.PlaceId ?? property.Id, command.ReferenceNumber, command.StartDate, command.EndDate);
        var agreement = OwnershipAgreement.Draft(property.Id, property.OperatorOrganizationId, terms, await ownerships.FindForPropertyAsync(property.Id, ct));
        repository.Add(agreement);
        return agreement.Id;
    }

    public async Task ChangeStatusAsync(ChangeAgreementStatusCommand command, CancellationToken ct)
    {
        var agreement = await repository.FindAsync(command.PropertyId, command.AgreementId, ct) ?? throw new NotFoundException(AgreementErrorCodes.NotFound);
        repository.ExpectVersion(agreement, command.Version);
        agreement.MoveTo(command.Status);
    }

    /// <summary>No share vouches for the owner of a part, so the owner has to be one the caller may see.</summary>
    private async Task EnsurePartiesExistAsync(DraftAgreementCommand command, CancellationToken ct)
    {
        if (!(await places.FindAsync([command.PropertyId], ct)).Any(x => x.Id == command.PlaceId && x.Coverage == command.Coverage))
            throw new NotFoundException(AgreementErrorCodes.PlaceNotFound);
        if (await owners.FindAsync(command.OwnerId, ct) is null) throw new NotFoundException(OwnerErrorCodes.NotFound);
    }
}
