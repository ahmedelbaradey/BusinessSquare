using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Repositories;

internal sealed class UnitRepository(InventoryDbContext db) : Repository<InventoryDbContext, Unit>(db)
{
    public Task<Unit?> FindAsync(Guid id, CancellationToken ct) => Db.Units.SingleOrDefaultAsync(x => x.Id == id, ct);

    /// <summary>Whoever records an agreement for a place in the property takes the same lock, so it cannot be deleted meanwhile.</summary>
    public Task LockStructureAsync(Guid propertyId, CancellationToken ct) => Db.LockAsync(propertyId, ct);

    /// <summary>Loads the unit with its files. Whoever else asks for it waits, so the file limit holds and a published unit keeps an image.</summary>
    public async Task<Unit?> FindWithMediaAsync(Guid id, CancellationToken ct)
    {
        await Db.LockAsync(id, ct);
        return await Db.Units.Include(x => x.Media).SingleOrDefaultAsync(x => x.Id == id, ct);
    }
}
