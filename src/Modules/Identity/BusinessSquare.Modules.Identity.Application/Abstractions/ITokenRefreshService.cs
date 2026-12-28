using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface ITokenRefreshService
{
    /// <summary>Rotates the refresh token. Null when it is unknown, expired, already used, or its session has ended.</summary>
    Task<AuthTokens?> RefreshAsync(string refreshToken, CancellationToken ct);
}
