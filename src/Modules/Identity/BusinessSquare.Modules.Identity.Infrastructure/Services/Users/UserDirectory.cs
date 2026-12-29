using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

internal sealed class UserDirectory(IdentityModuleDbContext db, ILookupNormalizer normalizer) : IUserDirectory
{
    public async Task<Guid?> FindByEmailAsync(string email, CancellationToken ct)
    {
        var normalized = normalizer.NormalizeEmail(email.Trim());
        return await db.Users.Where(x => x.NormalizedEmail == normalized).Select(x => (Guid?)x.Id).SingleOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyDictionary<Guid, UserProfile>> GetProfilesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct) =>
        await db.Users.Where(x => userIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, x => new UserProfile(x.FullName, x.Email!), ct);

    public async Task<IReadOnlyList<Guid>> GetOrganizationsWithAsync(string permission, Guid userId, CancellationToken ct) =>
        await db.OrganizationRoles
            .Where(x => x.UserId == userId && db.RoleClaims.Any(c => c.RoleId == x.RoleId && c.ClaimType == TokenClaims.Permission && c.ClaimValue == permission))
            .Select(x => x.OrganizationId).Distinct().ToListAsync(ct);

    public async Task<IReadOnlyDictionary<Guid, UserProfile>> GetHoldersAsync(string permission, IReadOnlyCollection<Guid> organizationIds, CancellationToken ct) =>
        await db.Users
            .Where(x => x.AccountStatus == AccountStatus.Active && db.OrganizationRoles.Any(r => r.UserId == x.Id && organizationIds.Contains(r.OrganizationId)
                && db.RoleClaims.Any(c => c.RoleId == r.RoleId && c.ClaimType == TokenClaims.Permission && c.ClaimValue == permission)))
            .ToDictionaryAsync(x => x.Id, x => new UserProfile(x.FullName, x.Email!), ct);
}
