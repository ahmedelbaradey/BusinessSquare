using BusinessSquare.Modules.Tenancy.Domain;

namespace BusinessSquare.Modules.Tenancy.Application.Abstractions;

public interface ITenantMembershipWriter
{
    Task AddAsync(Guid tenantId, Guid userId, TenantMemberRole role, CancellationToken ct);
    Task RemoveAsync(Guid tenantId, Guid userId, CancellationToken ct);
}
