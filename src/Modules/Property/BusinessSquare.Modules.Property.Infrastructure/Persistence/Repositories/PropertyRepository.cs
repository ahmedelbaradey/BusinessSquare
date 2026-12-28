using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Properties.Infrastructure.Persistence.Repositories;

internal sealed class PropertyRepository(PropertyDbContext db) : Repository<PropertyDbContext, Property>(db)
{
    public Task<Property?> FindAsync(Guid id, CancellationToken ct) => Db.Properties.SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> HasBuildingsAsync(Guid id, CancellationToken ct) => Db.Buildings.AnyAsync(x => x.PropertyId == id, ct);
}
