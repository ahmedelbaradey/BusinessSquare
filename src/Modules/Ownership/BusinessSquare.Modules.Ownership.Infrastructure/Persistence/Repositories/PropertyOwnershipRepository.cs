using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Repositories;

internal sealed class PropertyOwnershipRepository(OwnershipDbContext db) : Repository<OwnershipDbContext, PropertyOwnership>(db)
{
    public Task<List<PropertyOwnership>> FindForPropertyAsync(Guid propertyId, CancellationToken ct) =>
        Db.Ownerships.Where(x => x.PropertyId == propertyId).ToListAsync(ct);

    public Task<PropertyOwnership?> FindAsync(Guid propertyId, Guid id, CancellationToken ct) =>
        Db.Ownerships.SingleOrDefaultAsync(x => x.Id == id && x.PropertyId == propertyId, ct);

    /// <summary>Two people assigning shares at once must not add up to more than 100%.</summary>
    public Task LockPropertyAsync(Guid propertyId, CancellationToken ct) => Db.LockAsync(propertyId, ct);
}
