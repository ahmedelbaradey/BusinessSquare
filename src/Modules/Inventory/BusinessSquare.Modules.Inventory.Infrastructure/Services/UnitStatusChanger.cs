using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Services;

internal sealed class UnitStatusChanger(UnitRepository repository) : IUnitStatusChanger
{
    public async Task ApplyAsync(Guid id, uint version, Action<Unit> change, CancellationToken ct)
    {
        var unit = await repository.FindWithMediaAsync(id, ct) ?? throw new NotFoundException(UnitErrorCodes.NotFound);
        repository.ExpectVersion(unit, version);
        change(unit);
    }
}
