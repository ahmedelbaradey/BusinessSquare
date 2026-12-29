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
        var groups = await db.Units.GroupBy(x => new { x.PhysicalStatus, x.AvailabilityStatus, x.CommercialStatus }).Select(x => new { x.Key, Count = x.Count() }).ToListAsync(ct);
        int Labelled(UnitLabel label) => groups.Where(x => UnitLabels.For(x.Key.PhysicalStatus, x.Key.AvailabilityStatus, x.Key.CommercialStatus) == label).Sum(x => x.Count);
        return new UnitCounts(groups.Sum(x => x.Count), Labelled(UnitLabel.Available), Labelled(UnitLabel.Occupied));
    }

    public async Task<IReadOnlyList<UnitPlace>> GetPlacesAsync(IReadOnlyCollection<Guid> propertyIds, CancellationToken ct) =>
        await db.Units.Where(x => propertyIds.Contains(x.PropertyId)).OrderBy(x => x.Code).Select(x => new UnitPlace(x.Id, x.FloorId, x.Code)).ToListAsync(ct);

    private Task<bool> AnyAsync(Expression<Func<Unit, bool>> predicate, CancellationToken ct) =>
        db.Units.IgnoreQueryFilters([ModuleDbContext.ScopeFilter]).AnyAsync(predicate, ct);
}
