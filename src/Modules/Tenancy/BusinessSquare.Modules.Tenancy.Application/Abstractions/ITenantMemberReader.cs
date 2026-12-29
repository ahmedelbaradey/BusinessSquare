using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Dtos;

namespace BusinessSquare.Modules.Tenancy.Application.Abstractions;

public interface ITenantMemberReader
{
    /// <summary>Without their names, which belong to Identity.</summary>
    Task<IReadOnlyList<TenantMemberDto>> ListAsync(Guid tenantId, CancellationToken ct);
}
