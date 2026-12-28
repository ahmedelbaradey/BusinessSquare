using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Properties.Infrastructure.Persistence.Repositories;

internal sealed class FloorRepository(PropertyDbContext db) : Repository<PropertyDbContext, Floor>(db)
{
    public Task<Floor?> FindAsync(Guid propertyId, Guid id, CancellationToken ct) =>
        Db.Floors.SingleOrDefaultAsync(x => x.Id == id && x.Building.PropertyId == propertyId, ct);
}
