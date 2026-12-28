using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.BuildingBlocks.Infrastructure;

/// <summary>Scoped per request. Fails closed: an uninitialized scope matches no organization and no tenant.</summary>
public sealed class AccessScope : IAccessScope
{
    public bool IsUnrestricted { get; private set; }
    public List<Guid> OrganizationIds { get; private set; } = [];
    public List<Guid> TenantIds { get; private set; } = [];

    public bool CanAccessOrganization(Guid organizationId) => IsUnrestricted || OrganizationIds.Contains(organizationId);

    public void GrantUnrestricted() => IsUnrestricted = true;

    public void Grant(IEnumerable<Guid> organizationIds, IEnumerable<Guid> tenantIds)
    {
        OrganizationIds = organizationIds.Distinct().ToList();
        TenantIds = tenantIds.Distinct().ToList();
    }
}
