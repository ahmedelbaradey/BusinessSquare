using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Dtos;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Sessions;

internal sealed class SessionReader(IdentityModuleDbContext db, TimeProvider clock) : ISessionReader
{
    public async Task<IReadOnlyList<SessionDto>> ListActiveAsync(Guid userId, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        return await db.Sessions
            .Where(x => x.UserId == userId && x.TerminatedAt == null && x.ExpiresAt > now)
            .OrderByDescending(x => x.LastActivityAt)
            .Select(x => new SessionDto(x.Id, x.CreatedAt, x.LastActivityAt, x.ExpiresAt, x.IpAddress, x.UserAgent))
            .ToListAsync(ct);
    }
}
