using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Organizations.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Organizations.Infrastructure.Services;

internal sealed class OrganizationDirectory(OrganizationsDbContext db) : IOrganizationDirectory
{
    // Runs while the caller's scope is still being worked out, so it must not depend on that scope.
    public async Task<IReadOnlyList<Guid>> ExpandToBranchesAsync(IReadOnlyCollection<Guid> organizationIds, CancellationToken ct) =>
        await db.Organizations.IgnoreQueryFilters([ModuleDbContext.ScopeFilter])
            .Where(x => x.IsActive && (organizationIds.Contains(x.Id) || (x.ParentOrganizationId != null && organizationIds.Contains(x.ParentOrganizationId.Value))))
            .Select(x => x.Id)
            .ToListAsync(ct);

    public Task<bool> IsActiveAsync(Guid organizationId, CancellationToken ct) =>
        db.Organizations.AnyAsync(x => x.Id == organizationId && x.IsActive, ct);

    public async Task<IReadOnlyDictionary<Guid, LocalizedName>> GetNamesAsync(IReadOnlyCollection<Guid> organizationIds, CancellationToken ct) =>
        await db.Organizations.Where(x => organizationIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => new LocalizedName(x.NameAr, x.NameEn), ct);
}
