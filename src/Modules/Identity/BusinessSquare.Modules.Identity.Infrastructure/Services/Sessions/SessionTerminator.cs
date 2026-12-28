using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Sessions;

internal sealed class SessionTerminator(IdentityModuleDbContext db, TimeProvider clock) : ISessionTerminator
{
    public async Task TerminateAsync(Guid sessionId, SessionTerminationReason reason, CancellationToken ct)
    {
        var session = await db.Sessions.SingleOrDefaultAsync(x => x.Id == sessionId, ct);
        session?.Terminate(reason, clock.GetUtcNow());
    }

    public async Task TerminateAllAsync(Guid userId, SessionTerminationReason reason, Guid? exceptSessionId, CancellationToken ct)
    {
        var sessions = await db.Sessions
            .Where(x => x.UserId == userId && x.TerminatedAt == null && x.Id != exceptSessionId)
            .ToListAsync(ct);
        foreach (var session in sessions)
            session.Terminate(reason, clock.GetUtcNow());
    }
}
