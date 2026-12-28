using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services;

/// <summary>Records security-relevant changes to accounts and roles.</summary>
internal sealed class UserAuditTrail(IdentityModuleDbContext db, ICurrentUserService currentUser, TimeProvider clock)
{
    private const int MaxDetails = 1000;

    /// <summary>Something the user did to their own account, possibly before being signed in.</summary>
    public void RecordOwn(Guid userId, string action, string? details) => Add(userId, userId, action, details);

    /// <summary>Something the signed-in administrator did to an account, or to a role when no user is given.</summary>
    public void RecordAdministration(Guid? userId, string action, string? details) => Add(userId, currentUser.UserId, action, details);

    private void Add(Guid? userId, Guid? actorId, string action, string? details) => db.AuditHistory.Add(new UserAuditHistory
    {
        UserId = userId,
        ActorId = actorId,
        Action = action,
        Details = details?.Length > MaxDetails ? details[..MaxDetails] : details,
        OccurredAt = clock.GetUtcNow()
    });
}
