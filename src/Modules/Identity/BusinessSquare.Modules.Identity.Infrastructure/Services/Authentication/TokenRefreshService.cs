using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;

internal sealed class TokenRefreshService(
    IdentityModuleDbContext db, UserManager<User> users, AuthTokenIssuer issuer, UserAuditTrail audit, JwtSettings settings,
    TimeProvider clock, ILogger<TokenRefreshService> logger) : ITokenRefreshService
{
    /// <summary>Two tabs can race to refresh with the same token. Inside this window the loser is only refused.</summary>
    private static readonly TimeSpan ReuseGrace = TimeSpan.FromSeconds(30);

    public async Task<AuthTokens?> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var hash = RefreshTokenSecret.Hash(refreshToken);

        // Claim the token atomically: of any number of concurrent requests, one wins.
        var claimed = await db.RefreshTokens
            .Where(x => x.TokenHash == hash && x.UsedAt == null)
            .ExecuteUpdateAsync(x => x.SetProperty(t => t.UsedAt, now), ct) == 1;

        var stored = await db.RefreshTokens.Include(x => x.Session).SingleOrDefaultAsync(x => x.TokenHash == hash, ct);
        if (stored is null) return null;

        if (!claimed)
        {
            if (now - stored.UsedAt > ReuseGrace)
            {
                stored.Session.Terminate(SessionTerminationReason.RefreshTokenReuse, now);
                audit.RecordOwn(stored.UserId, "RefreshTokenReuse", $"Session {stored.SessionId} revoked");
                logger.LogWarning("Refresh token reuse for user {UserId}; session {SessionId} revoked", stored.UserId, stored.SessionId);
            }
            return null;
        }

        if (stored.ExpiresAt <= now || !stored.Session.IsActive(now)) return null;

        var user = await users.FindByIdAsync(stored.UserId.ToString());
        if (user is not { AccountStatus: AccountStatus.Active }) return null;

        stored.Session.LastActivityAt = now;
        stored.Session.ExpiresAt = now.AddDays(settings.RefreshTokenDays);
        return await issuer.IssueAsync(user, stored.Session, ct);
    }
}
