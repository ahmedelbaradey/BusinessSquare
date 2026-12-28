using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;

/// <summary>Issues the access and refresh token pair for a live session.</summary>
internal sealed class AuthTokenIssuer(IdentityModuleDbContext db, UserGrantsReader grants, AccessTokenFactory accessTokens, TimeProvider clock)
{
    public async Task<AuthTokens> IssueAsync(User user, UserSession session, CancellationToken ct)
    {
        var (roles, permissions) = await grants.GetAsync(user.Id, ct);
        var (accessToken, accessExpires) = accessTokens.Issue(user, session.Id, roles, permissions);
        var refreshToken = RefreshTokenSecret.Generate();
        db.RefreshTokens.Add(new UserRefreshToken
        {
            SessionId = session.Id,
            UserId = user.Id,
            TokenHash = RefreshTokenSecret.Hash(refreshToken),
            CreatedAt = clock.GetUtcNow(),
            ExpiresAt = session.ExpiresAt
        });
        return new AuthTokens(accessToken, accessExpires, refreshToken, session.ExpiresAt);
    }
}
