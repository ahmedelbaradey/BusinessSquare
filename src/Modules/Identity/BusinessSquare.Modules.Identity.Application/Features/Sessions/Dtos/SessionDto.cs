namespace BusinessSquare.Modules.Identity.Application.Features.Sessions.Dtos;

public sealed record SessionDto(Guid Id, DateTimeOffset CreatedAt, DateTimeOffset LastActivityAt, DateTimeOffset ExpiresAt, string? IpAddress, string? UserAgent);
