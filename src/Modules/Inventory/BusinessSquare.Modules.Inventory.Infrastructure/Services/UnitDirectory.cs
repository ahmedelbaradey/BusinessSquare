using System.Linq.Expressions;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Services;

internal sealed class UnitDirectory(InventoryDbContext db) : IUnitDirectory
{
    public Task<bool> AnyInPropertyAsync(Guid propertyId, CancellationToken ct) => AnyAsync(x => x.PropertyId == propertyId, ct);
    public Task<bool> AnyInBuildingAsync(Guid buildingId, CancellationToken ct) => AnyAsync(x => x.BuildingId == buildingId, ct);
    public Task<bool> AnyOnFloorAsync(Guid floorId, CancellationToken ct) => AnyAsync(x => x.FloorId == floorId, ct);

    public async Task<UnitCounts> CountAsync(CancellationToken ct)
    {
        var counts = await db.Units.GroupBy(x => x.AvailabilityStatus).Select(x => new { x.Key, Count = x.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count, ct);
        return new UnitCounts(counts.Values.Sum(), counts.GetValueOrDefault(AvailabilityStatus.Available), counts.GetValueOrDefault(AvailabilityStatus.Occupied));
    }

    private Task<bool> AnyAsync(Expression<Func<Unit, bool>> predicate, CancellationToken ct) =>
        db.Units.IgnoreQueryFilters([ModuleDbContext.ScopeFilter]).AnyAsync(predicate, ct);
}
