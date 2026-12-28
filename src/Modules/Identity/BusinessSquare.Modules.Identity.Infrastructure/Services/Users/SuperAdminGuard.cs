using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

/// <summary>Makes sure somebody can always administer the system.</summary>
internal sealed class SuperAdminGuard(IdentityModuleDbContext db)
{
    private static readonly Guid ChangeLock = new("0199d3a0-0000-7000-8000-000000000001");

    /// <summary>One change at a time, so two requests cannot each remove what they think is the second-to-last super admin.</summary>
    public Task LockAsync(CancellationToken ct) => db.LockAsync(ChangeLock, ct);

    /// <summary>Call after <see cref="LockAsync"/>, before the user stops being an active super admin.</summary>
    public async Task EnsureAnotherRemainsAsync(Guid userId, CancellationToken ct)
    {
        var admins = await db.UserRoles.Where(x => x.Role.Name == SystemRoles.SuperAdmin && x.User.AccountStatus == AccountStatus.Active)
            .Select(x => x.UserId).ToListAsync(ct);
        if (admins.All(x => x == userId)) throw new BusinessRuleException(UserErrorCodes.LastSuperAdmin);
    }
}
