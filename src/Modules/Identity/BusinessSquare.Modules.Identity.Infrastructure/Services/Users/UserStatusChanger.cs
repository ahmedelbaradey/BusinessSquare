using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

internal sealed class UserStatusChanger(IdentityModuleDbContext db, SuperAdminGuard superAdmins, UserAuditTrail audit) : IUserStatusChanger
{
    public async Task ChangeAsync(Guid userId, AccountStatus status, string? reason, CancellationToken ct)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == userId, ct) ?? throw new NotFoundException(UserErrorCodes.NotFound);
        if (status == AccountStatus.Suspended)
        {
            await superAdmins.LockAsync(ct);
            await superAdmins.EnsureAnotherRemainsAsync(userId, ct);
        }
        user.AccountStatus = status;
        user.LastStatusReason = reason;
        audit.RecordAdministration(userId, status == AccountStatus.Suspended ? "Suspended" : "Reactivated", reason);
    }
}
