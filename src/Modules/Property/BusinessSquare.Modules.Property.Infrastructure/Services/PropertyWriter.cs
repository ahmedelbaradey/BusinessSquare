using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Application.Abstractions;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.CreateProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.UpdateProperty;
using BusinessSquare.Modules.Properties.Domain;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence.Repositories;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Properties.Infrastructure.Services;

internal sealed class PropertyWriter(
    PropertyRepository repository, PropertyStructureLock structureLock, IOrganizationDirectory organizations, IUnitDirectory units,
    IAgreementDirectory agreements) : IPropertyWriter
{
    public async Task<Guid> CreateAsync(CreatePropertyCommand command, CancellationToken ct)
    {
        // The directory only knows organizations inside the caller's scope, so this is the access check too.
        if (!await organizations.IsActiveAsync(command.OperatorOrganizationId, ct)) throw new NotFoundException(OrganizationErrorCodes.NotFound);
        var property = Property.Create(command.OperatorOrganizationId, command.Code, command.Details);
        repository.Add(property);
        return property.Id;
    }

    public async Task UpdateAsync(UpdatePropertyCommand command, CancellationToken ct)
    {
        var property = await FindAsync(command.Id, ct);
        repository.ExpectVersion(property, command.Version);
        property.Update(command.Details, command.IsActive);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var property = await FindAsync(id, ct);
        await structureLock.AcquireAsync(id, ct);
        if (await repository.HasBuildingsAsync(id, ct) || await units.AnyInPropertyAsync(id, ct)) throw new BusinessRuleException(PropertyErrorCodes.NotEmpty);
        if (await agreements.AnyCoversAsync(id, ct)) throw new BusinessRuleException(AgreementErrorCodes.StillCovers);
        repository.Remove(property);
    }

    private async Task<Property> FindAsync(Guid id, CancellationToken ct) =>
        await repository.FindAsync(id, ct) ?? throw new NotFoundException(PropertyErrorCodes.NotFound);
}
