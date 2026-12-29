using BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;

/// <summary>The roles a user holds and the permissions those roles add up to.</summary>
internal sealed class UserGrantsReader(IdentityModuleDbContext db)
{
    /// <summary>The roles that belong to no organization, and every permission the user has somewhere. Where is checked on each request.</summary>
    public async Task<(List<string> Roles, List<string> Permissions)> GetAsync(Guid userId, CancellationToken ct)
    {
        var roles = await db.UserRoles.Where(x => x.UserId == userId).Select(x => x.Role.Name!).ToListAsync(ct);
        var permissions = await db.RoleClaims
            .Where(x => db.UserRoles.Any(r => r.UserId == userId && r.RoleId == x.RoleId) || db.OrganizationRoles.Any(r => r.UserId == userId && r.RoleId == x.RoleId))
            .Select(x => x.ClaimValue!).Distinct().ToListAsync(ct);
        return (roles, permissions);
    }

    /// <summary>The permissions a user has in each organization where they hold a role. Branches of a company are not listed.</summary>
    public async Task<List<OrganizationPermissionsDto>> GetByOrganizationAsync(Guid userId, CancellationToken ct)
    {
        var granted = await db.OrganizationRoles.Where(x => x.UserId == userId)
            .Join(db.RoleClaims, x => x.RoleId, x => x.RoleId, (held, claim) => new { held.OrganizationId, Permission = claim.ClaimValue! })
            .Distinct().ToListAsync(ct);
        return [.. granted.GroupBy(x => x.OrganizationId, x => x.Permission).Select(x => new OrganizationPermissionsDto(x.Key, [.. x]))];
    }
}
