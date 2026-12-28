using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;

/// <summary>The roles a user holds and the permissions those roles add up to.</summary>
internal sealed class UserGrantsReader(IdentityModuleDbContext db)
{
    public async Task<(List<string> Roles, List<string> Permissions)> GetAsync(Guid userId, CancellationToken ct)
    {
        var roles = await db.UserRoles.Where(x => x.UserId == userId).Select(x => new { x.RoleId, x.Role.Name }).ToListAsync(ct);
        var roleIds = roles.Select(x => x.RoleId).ToList();
        var permissions = await db.RoleClaims.Where(x => roleIds.Contains(x.RoleId)).Select(x => x.ClaimValue!).Distinct().ToListAsync(ct);
        return (roles.Select(x => x.Name!).ToList(), permissions);
    }
}
