using System.Security.Claims;
using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Identity.Domain;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;

internal sealed class AccessTokenFactory(JwtSettings settings, TimeProvider clock)
{
    public (string Token, DateTimeOffset ExpiresAt) Issue(User user, Guid sessionId, IEnumerable<string> roles, IEnumerable<string> permissions)
    {
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(settings.AccessTokenMinutes);
        var claims = new List<Claim>
        {
            new(TokenClaims.UserId, user.Id.ToString()),
            new(TokenClaims.SessionId, sessionId.ToString()),
            new(TokenClaims.Name, user.FullName),
            new(TokenClaims.Email, user.Email!)
        };
        claims.AddRange(roles.Select(x => new Claim(TokenClaims.Role, x)));
        claims.AddRange(permissions.Select(x => new Claim(TokenClaims.Permission, x)));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expires.UtcDateTime,
            SigningCredentials = new SigningCredentials(settings.SigningKey, SecurityAlgorithms.HmacSha256)
        });
        return (token, expires);
    }
}
