using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;

internal sealed class ViewingRepository(LeasingDbContext db) : Repository<LeasingDbContext, Viewing>(db)
{
    /// <summary>Loads the viewing once nobody else is working on its request, which has the same lock.</summary>
    /// <param name="employeeId">When given, the viewing or its request has to be theirs.</param>
    public async Task<Viewing?> FindLockedAsync(Guid id, Guid? employeeId, CancellationToken ct)
    {
        var found = Db.Viewings.Where(x => x.Id == id && (employeeId == null || x.EmployeeId == employeeId || Db.Leads.Any(l => l.Id == x.LeadId && l.EmployeeId == employeeId)));
        if (await found.Select(x => (Guid?)x.LeadId).SingleOrDefaultAsync(ct) is not { } leadId) return null;
        await Db.LockAsync(leadId, ct);
        return await found.SingleOrDefaultAsync(ct);
    }

    public Task<bool> HasPlannedAsync(Guid leadId, CancellationToken ct) => Db.Viewings.AnyAsync(x => x.LeadId == leadId && x.Status == ViewingStatus.Confirmed, ct);

    public Task<List<Viewing>> ListOfLeadAsync(Guid leadId, CancellationToken ct) => Db.Viewings.Where(x => x.LeadId == leadId).OrderBy(x => x.CreatedAt).ToListAsync(ct);
}
