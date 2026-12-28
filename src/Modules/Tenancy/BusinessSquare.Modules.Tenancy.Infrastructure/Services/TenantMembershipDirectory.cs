using BusinessSquare.Modules.Tenancy.Domain;
using BusinessSquare.Modules.Tenancy.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Services;

internal sealed class TenantMembershipDirectory(TenancyDbContext db) : ITenantMembershipDirectory
{
    // Runs while the caller's scope is still being worked out, so it filters by the user alone.
    public async Task<IReadOnlyList<Guid>> GetTenantMembershipsAsync(Guid userId, CancellationToken ct) =>
        await db.Memberships.IgnoreQueryFilters()
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .Join(db.Tenants.IgnoreQueryFilters().Where(t => t.Status == TenantStatus.Active && !t.IsDeleted), m => m.TenantId, t => t.Id, (m, t) => t.Id)
            .ToListAsync(ct);
}
