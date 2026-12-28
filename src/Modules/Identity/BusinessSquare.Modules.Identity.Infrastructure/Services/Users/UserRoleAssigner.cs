using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

internal sealed class UserRoleAssigner(IdentityModuleDbContext db, SuperAdminGuard superAdmins, UserAuditTrail audit) : IUserRoleAssigner
{
    public async Task SetAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken ct)
    {
        if (!await db.Users.AnyAsync(x => x.Id == userId, ct)) throw new NotFoundException(UserErrorCodes.NotFound);

        var wanted = await db.Roles.Where(x => roles.Contains(x.Name!)).ToListAsync(ct);
        if (wanted.Count != roles.Distinct().Count()) throw new NotFoundException(RoleErrorCodes.NotFound);

        await superAdmins.LockAsync(ct);
        var current = await db.UserRoles.Include(x => x.Role).Where(x => x.UserId == userId).ToListAsync(ct);
        var losesSuperAdmin = current.Any(x => x.Role.Name == SystemRoles.SuperAdmin) && wanted.All(x => x.Name != SystemRoles.SuperAdmin);
        if (losesSuperAdmin) await superAdmins.EnsureAnotherRemainsAsync(userId, ct);

        db.UserRoles.RemoveRange(current.Where(x => wanted.All(w => w.Id != x.RoleId)));
        db.UserRoles.AddRange(wanted.Where(w => current.All(x => x.RoleId != w.Id)).Select(w => new UserRole { UserId = userId, RoleId = w.Id }));
        audit.RecordAdministration(userId, "RolesChanged", string.Join(", ", roles));
    }
}
