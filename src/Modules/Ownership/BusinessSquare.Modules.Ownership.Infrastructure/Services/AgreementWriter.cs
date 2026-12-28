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
    AgreementRepository repository, PropertyOwnershipRepository ownerships, OwnedPropertyLookup properties) : IAgreementWriter
{
    public async Task<Guid> DraftAsync(DraftAgreementCommand command, CancellationToken ct)
    {
        var property = await properties.FindAsync(command.PropertyId, ct);
        var agreement = OwnershipAgreement.Draft(property.Id, property.OperatorOrganizationId, command.OwnerId, command.Type, command.ReferenceNumber,
            command.StartDate, command.EndDate, property.OperatingModel, await ownerships.FindForPropertyAsync(property.Id, ct));
        repository.Add(agreement);
        return agreement.Id;
    }

    public async Task ChangeStatusAsync(ChangeAgreementStatusCommand command, CancellationToken ct)
    {
        var agreement = await repository.FindAsync(command.PropertyId, command.AgreementId, ct) ?? throw new NotFoundException(AgreementErrorCodes.NotFound);
        repository.ExpectVersion(agreement, command.Version);
        agreement.MoveTo(command.Status);
    }
}
