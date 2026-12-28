using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Sessions;

internal sealed class SessionValidator(IdentityModuleDbContext db, TimeProvider clock) : ISessionValidator
{
    public Task<bool> IsActiveAsync(Guid sessionId, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        return (from session in db.Sessions
                join user in db.Users on session.UserId equals user.Id
                where session.Id == sessionId && session.TerminatedAt == null && session.ExpiresAt > now
                      && user.AccountStatus == AccountStatus.Active
                select session.Id).AnyAsync(ct);
    }
}
