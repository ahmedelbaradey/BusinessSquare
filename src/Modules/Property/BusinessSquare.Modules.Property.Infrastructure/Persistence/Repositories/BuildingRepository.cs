using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Properties.Infrastructure.Persistence.Repositories;

internal sealed class BuildingRepository(PropertyDbContext db) : Repository<PropertyDbContext, Building>(db)
{
    public Task<Building?> FindAsync(Guid propertyId, Guid id, CancellationToken ct) =>
        Db.Buildings.SingleOrDefaultAsync(x => x.Id == id && x.PropertyId == propertyId, ct);

    public Task<bool> HasFloorsAsync(Guid id, CancellationToken ct) => Db.Floors.AnyAsync(x => x.BuildingId == id, ct);
}
