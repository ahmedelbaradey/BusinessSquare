using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Services;

/// <summary>
/// There is no foreign key between modules, so this is what guarantees a unit's floor exists: take the property's structure
/// lock (the one the Property module takes before deleting structure), then look again. A concurrent delete either finishes
/// first (floor not found) or waits and then sees the unit.
/// </summary>
internal sealed class FloorReservation(InventoryDbContext db, IPropertyDirectory properties)
{
    public async Task<UnitLocation> ReserveAsync(Guid floorId, CancellationToken ct)
    {
        var floor = await FindAsync(floorId, ct);
        await db.LockAsync(floor.PropertyId, ct);
        floor = await FindAsync(floorId, ct);
        return new UnitLocation(floor.FloorId, floor.BuildingId, floor.PropertyId, floor.OperatorOrganizationId);
    }

    private async Task<FloorLocation> FindAsync(Guid floorId, CancellationToken ct) =>
        await properties.FindFloorAsync(floorId, ct) ?? throw new NotFoundException(FloorErrorCodes.NotFound);
}
