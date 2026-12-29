using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Services;

internal sealed class OccupancyDirectory(InventoryDbContext db, IAgreementDirectory agreements, TimeProvider clock) : IOccupancyDirectory
{
    public async Task<OccupancyFigures> MeasureAsync(CancellationToken ct)
    {
        var isFill = await agreements.GetFillByPlaceAsync(clock.TodayInEgypt(), ct);
        var units = await db.Units.AsNoTracking()
            .Select(x => new { x.Id, x.FloorId, x.BuildingId, x.PropertyId, x.Type, x.AvailabilityStatus, x.CommercialStatus, x.AreaSqm }).ToListAsync(ct);
        var lettable = units.Where(x => LettableArea.Includes(x.Type, x.AvailabilityStatus, IsFill(x.Id, x.FloorId, x.BuildingId, x.PropertyId))).ToList();
        var occupied = lettable.Where(x => x.CommercialStatus == CommercialStatus.Occupied).ToList();
        var (occupiedArea, area) = (occupied.Sum(x => x.AreaSqm), lettable.Sum(x => x.AreaSqm));
        return new OccupancyFigures(area == 0 ? null : Math.Round(100 * occupiedArea / area, 1), occupiedArea, area, occupied.Count, lettable.Count);

        bool IsFill(params ReadOnlySpan<Guid> smallestFirst)
        {
            foreach (var place in smallestFirst)
                if (isFill.TryGetValue(place, out var fill)) return fill;
            return false;
        }
    }
}
