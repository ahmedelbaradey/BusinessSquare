using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.UpdateUnit;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Repositories;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Services;

internal sealed class UnitWriter(UnitRepository repository, FloorReservation floors, IAgreementDirectory agreements) : IUnitWriter
{
    public async Task<Guid> CreateAsync(CreateUnitCommand command, CancellationToken ct)
    {
        var unit = Unit.Create(command.Code, await floors.ReserveAsync(command.FloorId, ct), command.Details);
        repository.Add(unit);
        return unit.Id;
    }

    public async Task UpdateAsync(UpdateUnitCommand command, CancellationToken ct)
    {
        var unit = await FindAsync(command.Id, ct);
        repository.ExpectVersion(unit, command.Version);
        unit.Update(await floors.ReserveAsync(command.FloorId, ct), command.Details);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var unit = await FindAsync(id, ct);
        await repository.LockStructureAsync(unit.PropertyId, ct);
        unit.EnsureCanBeDeleted();
        if (await agreements.AnyCoversAsync(id, ct)) throw new BusinessRuleException(AgreementErrorCodes.StillCovers);
        repository.Remove(unit);
    }

    private async Task<Unit> FindAsync(Guid id, CancellationToken ct) =>
        await repository.FindAsync(id, ct) ?? throw new NotFoundException(UnitErrorCodes.NotFound);
}
