using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

namespace BusinessSquare.Modules.Properties.Infrastructure.Persistence;

/// <summary>
/// Held by everything that adds to or deletes from a property's structure, including unit creation in Inventory,
/// until the current transaction ends.
/// </summary>
internal sealed class PropertyStructureLock(PropertyDbContext db)
{
    public Task AcquireAsync(Guid propertyId, CancellationToken ct) => db.LockAsync(propertyId, ct);
}
