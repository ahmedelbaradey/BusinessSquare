using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

internal sealed class UserRoleAssigner(IdentityModuleDbContext db, UserAuditTrail audit) : IUserRoleAssigner
{
    private static readonly Guid RoleChangeLock = new("0199d3a0-0000-7000-8000-000000000001");

    public async Task SetAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken ct)
    {
        if (!await db.Users.AnyAsync(x => x.Id == userId, ct)) throw new NotFoundException(UserErrorCodes.NotFound);

        var wanted = await db.Roles.Where(x => roles.Contains(x.Name!)).ToListAsync(ct);
        if (wanted.Count != roles.Distinct().Count()) throw new NotFoundException(RoleErrorCodes.NotFound);

        // One role change at a time, so two requests cannot each remove what they think is the second-to-last super admin.
        await db.LockAsync(RoleChangeLock, ct);
        var current = await db.UserRoles.Include(x => x.Role).Where(x => x.UserId == userId).ToListAsync(ct);
        var losesSuperAdmin = current.Any(x => x.Role.Name == SystemRoles.SuperAdmin) && wanted.All(x => x.Name != SystemRoles.SuperAdmin);
        if (losesSuperAdmin && !await db.UserRoles.AnyAsync(x => x.UserId != userId && x.Role.Name == SystemRoles.SuperAdmin && x.User.AccountStatus == AccountStatus.Active, ct))
            throw new BusinessRuleException(UserErrorCodes.LastSuperAdmin);

        db.UserRoles.RemoveRange(current.Where(x => wanted.All(w => w.Id != x.RoleId)));
        db.UserRoles.AddRange(wanted.Where(w => current.All(x => x.RoleId != w.Id)).Select(w => new UserRole { UserId = userId, RoleId = w.Id }));
        audit.RecordAdministration(userId, "RolesChanged", string.Join(", ", roles));
    }
}
