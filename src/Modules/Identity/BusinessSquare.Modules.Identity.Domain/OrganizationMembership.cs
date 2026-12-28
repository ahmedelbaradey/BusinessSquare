using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Identity.Domain;

/// <summary>
/// Which organizations a staff member works for. A membership in a company also covers its branches.
/// Roles say what the user may do; memberships say where.
/// </summary>
public sealed class OrganizationMembership : Entity, IAuditable
{
    public required Guid UserId { get; init; }
    public required Guid OrganizationId { get; init; }
    public DateTimeOffset CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
}
