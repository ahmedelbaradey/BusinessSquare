using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Application.Abstractions;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.AddFloor;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.UpdateFloor;
using BusinessSquare.Modules.Properties.Domain;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence.Repositories;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Properties.Infrastructure.Services;

internal sealed class FloorWriter(
    FloorRepository repository, BuildingRepository buildings, PropertyStructureLock structureLock, IUnitDirectory units,
    IAgreementDirectory agreements) : IFloorWriter
{
    public async Task<Guid> AddAsync(AddFloorCommand command, CancellationToken ct)
    {
        await structureLock.AcquireAsync(command.PropertyId, ct);
        var building = await buildings.FindAsync(command.PropertyId, command.BuildingId, ct) ?? throw new NotFoundException(BuildingErrorCodes.NotFound);
        var floor = new Floor(building.Id, command.Number, command.GrossAreaSqm);
        repository.Add(floor);
        return floor.Id;
    }

    public async Task UpdateAsync(UpdateFloorCommand command, CancellationToken ct)
    {
        var floor = await FindAsync(command.PropertyId, command.FloorId, ct);
        repository.ExpectVersion(floor, command.Version);
        floor.ChangeArea(command.GrossAreaSqm);
    }

    public async Task DeleteAsync(Guid propertyId, Guid floorId, CancellationToken ct)
    {
        await structureLock.AcquireAsync(propertyId, ct);
        var floor = await FindAsync(propertyId, floorId, ct);
        if (await units.AnyOnFloorAsync(floorId, ct)) throw new BusinessRuleException(FloorErrorCodes.NotEmpty);
        if (await agreements.AnyCoversAsync(floorId, ct)) throw new BusinessRuleException(AgreementErrorCodes.StillCovers);
        repository.Remove(floor);
    }

    private async Task<Floor> FindAsync(Guid propertyId, Guid floorId, CancellationToken ct) =>
        await repository.FindAsync(propertyId, floorId, ct) ?? throw new NotFoundException(FloorErrorCodes.NotFound);
}
