namespace BusinessSquare.BuildingBlocks.Application;

/// <summary>
/// What the caller may see, resolved on the server from their memberships on every request.
/// Nothing in here ever comes from a header, route or body. Until it is resolved it grants nothing.
/// </summary>
public interface IAccessScope
{
    /// <summary>True only for platform super admins.</summary>
    bool IsUnrestricted { get; }
    List<Guid> OrganizationIds { get; }
    List<Guid> TenantIds { get; }
    bool CanAccessOrganization(Guid organizationId);
}
