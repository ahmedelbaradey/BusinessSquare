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

    public async Task<IReadOnlyList<Guid>> GetOrganizationMembershipsAsync(Guid userId, CancellationToken ct) =>
        await db.OrganizationMemberships.Where(x => x.UserId == userId).Select(x => x.OrganizationId).ToListAsync(ct);
}
