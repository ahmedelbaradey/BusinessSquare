using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Repositories;

internal sealed class OwnerRepository(OwnershipDbContext db) : Repository<OwnershipDbContext, Owner>(db)
{
    public Task<Owner?> FindAsync(Guid id, CancellationToken ct) => Db.Owners.SingleOrDefaultAsync(x => x.Id == id, ct);
}
