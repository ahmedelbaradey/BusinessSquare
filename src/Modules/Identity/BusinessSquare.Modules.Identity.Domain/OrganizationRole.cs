using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Identity.Domain;

/// <summary>
/// A role a staff member holds in one organization. Someone may hold several, in several organizations.
/// Held in a company, it also covers the company's branches.
/// </summary>
public sealed class OrganizationRole : Entity, IAuditable
{
    public required Guid UserId { get; init; }
    public User User { get; init; } = null!;
    public required Guid OrganizationId { get; init; }
    public required Guid RoleId { get; init; }
    public Role Role { get; init; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
}
