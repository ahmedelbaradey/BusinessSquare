using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;

internal sealed class LeadRepository(LeasingDbContext db) : Repository<LeasingDbContext, Lead>(db)
{
    public Task<Lead?> FindAsync(Guid id, CancellationToken ct) => Db.Leads.SingleOrDefaultAsync(x => x.Id == id, ct);

    /// <summary>
    /// Loads the request once nobody else is working on it. The background job holds the same lock while it talks to the CRM, so
    /// an employee chosen meanwhile is neither lost nor refused.
    /// </summary>
    public async Task<Lead?> FindLockedAsync(Guid id, CancellationToken ct)
    {
        await Db.LockAsync(id, ct);
        return await FindAsync(id, ct);
    }

    /// <summary>The reference given to an earlier copy of the same submission. A second copy waits until the first is saved.</summary>
    public async Task<string?> FindReferenceAsync(Guid submissionId, CancellationToken ct)
    {
        await Db.LockAsync(submissionId, ct);
        return await Db.Leads.IgnoreQueryFilters().Where(x => x.SubmissionId == submissionId).Select(x => x.Reference).SingleOrDefaultAsync(ct);
    }

    /// <summary>The other requests that belong to the same deal in the CRM.</summary>
    public Task<List<Lead>> ListOthersOfDealAsync(Guid leadId, string dealId, CancellationToken ct) =>
        Db.Leads.Where(x => x.Id != leadId && Db.Deliveries.Any(d => d.LeadId == x.Id && d.DealId == dealId)).OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
}
