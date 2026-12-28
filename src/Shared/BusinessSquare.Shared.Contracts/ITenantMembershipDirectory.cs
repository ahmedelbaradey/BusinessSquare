namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Tenancy.</summary>
public interface ITenantMembershipDirectory
{
    Task<IReadOnlyList<Guid>> GetTenantMembershipsAsync(Guid userId, CancellationToken ct);
}
