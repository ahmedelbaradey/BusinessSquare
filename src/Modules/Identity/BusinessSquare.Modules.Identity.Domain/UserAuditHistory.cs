using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Identity.Domain;

public sealed class UserAuditHistory : Entity
{
    public Guid? UserId { get; init; }
    public Guid? ActorId { get; init; }
    public required string Action { get; init; }
    public string? Details { get; init; }
    public required DateTimeOffset OccurredAt { get; init; }
}
