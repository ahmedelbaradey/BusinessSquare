using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Repositories;

internal sealed class AgreementRepository(OwnershipDbContext db) : Repository<OwnershipDbContext, OwnershipAgreement>(db)
{
    public Task<OwnershipAgreement?> FindAsync(Guid propertyId, Guid id, CancellationToken ct) =>
        Db.Agreements.SingleOrDefaultAsync(x => x.Id == id && x.PropertyId == propertyId, ct);
}
