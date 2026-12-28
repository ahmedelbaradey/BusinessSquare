using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Repositories;

internal sealed class UnitMediaRepository(InventoryDbContext db) : Repository<InventoryDbContext, UnitMedia>(db)
{
    public Task<UnitMedia?> FindAsync(Guid unitId, Guid id, CancellationToken ct) =>
        Db.UnitMedia.SingleOrDefaultAsync(x => x.Id == id && x.UnitId == unitId, ct);
}
