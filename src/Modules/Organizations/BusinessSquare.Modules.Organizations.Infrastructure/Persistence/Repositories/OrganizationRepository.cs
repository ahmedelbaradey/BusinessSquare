using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Organizations.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Organizations.Infrastructure.Persistence.Repositories;

internal sealed class OrganizationRepository(OrganizationsDbContext db) : Repository<OrganizationsDbContext, Organization>(db)
{
    public Task<Organization?> FindAsync(Guid id, CancellationToken ct) => Db.Organizations.SingleOrDefaultAsync(x => x.Id == id, ct);
}
