using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Dtos;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Persistence.Readers;

internal sealed class TenantMemberReader(TenancyDbContext db) : ITenantMemberReader
{
    public async Task<IReadOnlyList<TenantMemberDto>> ListAsync(Guid tenantId, CancellationToken ct) =>
        await db.Tenants.AsNoTracking().Where(x => x.Id == tenantId)
            .Select(x => x.Memberships.OrderBy(m => m.CreatedAt).Select(m => new TenantMemberDto(m.UserId, m.Role, null)).ToList()).SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException(TenantErrorCodes.NotFound);
}
