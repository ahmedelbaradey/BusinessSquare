using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Domain;
using BusinessSquare.Modules.Tenancy.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Services;

internal sealed class TenantMembershipWriter(TenantRepository tenants, TenantMembershipRepository memberships) : ITenantMembershipWriter
{
    public async Task EnsureTenantExistsAsync(Guid tenantId, CancellationToken ct) => await FindAsync(tenantId, ct);

    public async Task AddAsync(Guid tenantId, Guid userId, TenantMemberRole role, CancellationToken ct) =>
        memberships.Add((await FindAsync(tenantId, ct)).AddMember(userId, role));

    public async Task RemoveAsync(Guid tenantId, Guid userId, CancellationToken ct) =>
        (await FindAsync(tenantId, ct)).RemoveMember(userId);

    private async Task<Tenant> FindAsync(Guid id, CancellationToken ct) =>
        await tenants.FindWithMembersAsync(id, ct) ?? throw new NotFoundException(TenantErrorCodes.NotFound);
}
