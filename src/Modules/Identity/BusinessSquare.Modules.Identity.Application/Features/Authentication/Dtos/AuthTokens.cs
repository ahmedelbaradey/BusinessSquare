namespace BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;

public sealed record AuthTokens(string AccessToken, DateTimeOffset AccessTokenExpiresAt, string RefreshToken, DateTimeOffset RefreshTokenExpiresAt);
