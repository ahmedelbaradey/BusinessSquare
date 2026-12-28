using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;

public sealed class JwtSettings
{
    public const string Section = "Jwt";
    public string Secret { get; init; } = "";
    public string Issuer { get; init; } = "BusinessSquare";
    public string Audience { get; init; } = "BusinessSquare";
    public int AccessTokenMinutes { get; init; } = 15;
    public int RefreshTokenDays { get; init; } = 7;

    public SymmetricSecurityKey SigningKey => new(Encoding.UTF8.GetBytes(Secret));

    public void Validate()
    {
        if (Encoding.UTF8.GetByteCount(Secret) < 32)
            throw new InvalidOperationException("Jwt:Secret must be configured with at least 32 bytes. Run scripts/init-dev.ps1 for local development.");
    }
}
