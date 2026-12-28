namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>Append-only change record, written in the same transaction as the change itself.</summary>
public sealed class AuditLogEntry
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required string EntityName { get; init; }
    public required Guid EntityId { get; init; }
    public required string Action { get; init; }

    /// <summary>JSON object: property name to { old, new }.</summary>
    public required string Changes { get; init; }
    public Guid? UserId { get; init; }
    public required DateTimeOffset OccurredAt { get; init; }
}
