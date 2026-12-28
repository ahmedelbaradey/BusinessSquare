using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Tenancy.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Persistence.Repositories;

internal sealed class TenantRepository(TenancyDbContext db) : Repository<TenancyDbContext, Tenant>(db)
{
    public Task<Tenant?> FindAsync(Guid id, CancellationToken ct) => Db.Tenants.SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<Tenant?> FindWithMembersAsync(Guid id, CancellationToken ct) =>
        Db.Tenants.Include(x => x.Memberships).SingleOrDefaultAsync(x => x.Id == id, ct);
}
