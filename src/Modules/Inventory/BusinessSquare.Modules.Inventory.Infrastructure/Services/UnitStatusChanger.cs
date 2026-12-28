using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Services;

internal sealed class UnitStatusChanger(UnitRepository repository) : IUnitStatusChanger
{
    public async Task ApplyAsync(Guid id, uint version, Action<Unit> change, CancellationToken ct)
    {
        var unit = await repository.FindAsync(id, ct) ?? throw new NotFoundException("unit.not_found");
        repository.ExpectVersion(unit, version);
        change(unit);
    }
}
