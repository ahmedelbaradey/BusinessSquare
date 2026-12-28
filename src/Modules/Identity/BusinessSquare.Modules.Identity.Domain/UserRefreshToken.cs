using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Identity.Domain;

/// <summary>Single-use. Only the hash is stored, so a database leak does not expose usable tokens.</summary>
public sealed class UserRefreshToken : Entity
{
    public required Guid SessionId { get; init; }
    public required Guid UserId { get; init; }
    public required string TokenHash { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public DateTimeOffset? UsedAt { get; init; }
    public UserSession Session { get; init; } = null!;
}
