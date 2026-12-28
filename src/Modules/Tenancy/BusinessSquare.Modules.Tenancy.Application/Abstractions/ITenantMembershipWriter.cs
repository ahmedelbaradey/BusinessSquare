using BusinessSquare.Modules.Tenancy.Domain;

namespace BusinessSquare.Modules.Tenancy.Application.Abstractions;

public interface ITenantMembershipWriter
{
    /// <summary>Refuses a tenant that is missing or outside the caller's scope.</summary>
    Task EnsureTenantExistsAsync(Guid tenantId, CancellationToken ct);
    Task AddAsync(Guid tenantId, Guid userId, TenantMemberRole role, CancellationToken ct);
    Task RemoveAsync(Guid tenantId, Guid userId, CancellationToken ct);
}
