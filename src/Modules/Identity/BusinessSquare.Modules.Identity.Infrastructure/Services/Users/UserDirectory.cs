using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

internal sealed class UserDirectory(IdentityModuleDbContext db) : IUserDirectory
{
    public Task<bool> ExistsAsync(Guid userId, CancellationToken ct) => db.Users.AnyAsync(x => x.Id == userId, ct);

    public async Task<IReadOnlyList<Guid>> GetOrganizationMembershipsAsync(Guid userId, CancellationToken ct) =>
        await db.OrganizationMemberships.Where(x => x.UserId == userId).Select(x => x.OrganizationId).ToListAsync(ct);
}
