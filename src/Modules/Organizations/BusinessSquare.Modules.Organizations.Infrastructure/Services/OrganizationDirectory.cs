using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Organizations.Domain;
using BusinessSquare.Modules.Organizations.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Organizations.Infrastructure.Services;

internal sealed class OrganizationDirectory(OrganizationsDbContext db) : IOrganizationDirectory
{
    // Runs while the caller's scope is still being worked out, so it must not depend on that scope.
    public async Task<ILookup<Guid, Guid>> ExpandToBranchesAsync(IReadOnlyCollection<Guid> organizationIds, CancellationToken ct)
    {
        var covered = await db.Organizations.IgnoreQueryFilters([ModuleDbContext.ScopeFilter])
            .Where(x => x.IsActive && (organizationIds.Contains(x.Id) || (x.ParentOrganizationId != null && organizationIds.Contains(x.ParentOrganizationId.Value))))
            .Select(x => new { x.Id, x.ParentOrganizationId })
            .ToListAsync(ct);
        return covered
            .SelectMany(x => new[] { x.Id, x.ParentOrganizationId }.OfType<Guid>().Where(organizationIds.Contains), (x, given) => (Given: given, x.Id))
            .ToLookup(x => x.Given, x => x.Id);
    }

    public async Task<IReadOnlyList<Guid>> GetWithCompanyAsync(Guid organizationId, CancellationToken ct)
    {
        var company = await db.Organizations.IgnoreQueryFilters([ModuleDbContext.ScopeFilter])
            .Where(x => x.Id == organizationId).Select(x => x.ParentOrganizationId).SingleOrDefaultAsync(ct);
        return company is { } parent ? [organizationId, parent] : [organizationId];
    }

    public Task<Guid?> FindCompanyAsync(string? code, CancellationToken ct) =>
        db.Organizations.IgnoreQueryFilters([ModuleDbContext.ScopeFilter]).Where(x => x.IsActive && x.Type == OrganizationType.OperatingCompany)
            .OrderByDescending(x => x.Code == code).ThenBy(x => x.CreatedAt).ThenBy(x => x.Id).Select(x => (Guid?)x.Id).FirstOrDefaultAsync(ct);

    public Task<bool> IsActiveAsync(Guid organizationId, CancellationToken ct) =>
        db.Organizations.AnyAsync(x => x.Id == organizationId && x.IsActive, ct);

    public async Task<IReadOnlyDictionary<Guid, LocalizedName>> GetNamesAsync(IReadOnlyCollection<Guid> organizationIds, CancellationToken ct) =>
        await db.Organizations.Where(x => organizationIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => new LocalizedName(x.NameAr, x.NameEn), ct);
}
