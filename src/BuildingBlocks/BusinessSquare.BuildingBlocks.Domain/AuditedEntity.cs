namespace BusinessSquare.BuildingBlocks.Domain;

/// <summary>Base for business records: audit stamps, soft delete and optimistic concurrency are applied by the persistence layer.</summary>
public abstract class AuditedEntity : Entity, IAuditable, ISoftDeletable
{
    public DateTimeOffset CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }

    /// <summary>Row version, mapped to PostgreSQL's xmin.</summary>
    public uint Version { get; private set; }
}
