using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Tenancy.Domain;

public sealed class TenantMembership : AuditedEntity
{
    private TenantMembership() { }

    internal TenantMembership(Guid tenantId, Guid userId, TenantMemberRole role)
    {
        TenantId = tenantId;
        UserId = userId;
        Role = role;
    }

    public Guid TenantId { get; private init; }
    public Guid UserId { get; private init; }
    public TenantMemberRole Role { get; private init; }
}
