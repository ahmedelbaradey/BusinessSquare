using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Identity.Domain;

/// <summary>One signed-in device. Every access token carries its session id and is rejected once the session ends.</summary>
public sealed class UserSession : Entity
{
    public required Guid UserId { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset ExpiresAt { get; set; }
    public required DateTimeOffset LastActivityAt { get; set; }
    public DateTimeOffset? TerminatedAt { get; private set; }
    public SessionTerminationReason? TerminationReason { get; private set; }
    public string? IpAddress { get; init; }
    public string? UserAgent { get; init; }

    public bool IsActive(DateTimeOffset now) => TerminatedAt is null && ExpiresAt > now;

    public void Terminate(SessionTerminationReason reason, DateTimeOffset now)
    {
        if (TerminatedAt is not null) return;
        TerminatedAt = now;
        TerminationReason = reason;
    }
}
