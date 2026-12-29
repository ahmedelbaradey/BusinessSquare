using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Application.Abstractions;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.AddBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.UpdateBuilding;
using BusinessSquare.Modules.Properties.Domain;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence.Repositories;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Properties.Infrastructure.Services;

internal sealed class BuildingWriter(
    BuildingRepository repository, PropertyRepository properties, PropertyStructureLock structureLock, IUnitDirectory units,
    IAgreementDirectory agreements) : IBuildingWriter
{
    public async Task<Guid> AddAsync(AddBuildingCommand command, CancellationToken ct)
    {
        await structureLock.AcquireAsync(command.PropertyId, ct);
        var property = await properties.FindAsync(command.PropertyId, ct) ?? throw new NotFoundException(PropertyErrorCodes.NotFound);
        var building = new Building(property.Id, command.Code, command.NameAr, command.NameEn);
        repository.Add(building);
        return building.Id;
    }

    public async Task UpdateAsync(UpdateBuildingCommand command, CancellationToken ct)
    {
        var building = await FindAsync(command.PropertyId, command.BuildingId, ct);
        repository.ExpectVersion(building, command.Version);
        building.Rename(command.NameAr, command.NameEn);
    }

    public async Task DeleteAsync(Guid propertyId, Guid buildingId, CancellationToken ct)
    {
        await structureLock.AcquireAsync(propertyId, ct);
        var building = await FindAsync(propertyId, buildingId, ct);
        if (await repository.HasFloorsAsync(buildingId, ct) || await units.AnyInBuildingAsync(buildingId, ct)) throw new BusinessRuleException(BuildingErrorCodes.NotEmpty);
        if (await agreements.AnyCoversAsync(buildingId, ct)) throw new BusinessRuleException(AgreementErrorCodes.StillCovers);
        repository.Remove(building);
    }

    private async Task<Building> FindAsync(Guid propertyId, Guid buildingId, CancellationToken ct) =>
        await repository.FindAsync(propertyId, buildingId, ct) ?? throw new NotFoundException(BuildingErrorCodes.NotFound);
}
