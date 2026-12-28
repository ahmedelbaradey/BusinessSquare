using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.ListTenants;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Persistence.Readers;

internal sealed class TenantReader(TenancyDbContext db) : ITenantReader
{
    public Task<PaginatedResult<TenantDto>> ListAsync(ListTenantsQuery query, CancellationToken ct)
    {
        var source = db.Tenants.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = query.Search.ToLikePattern();
            source = source.Where(x => EF.Functions.ILike(x.NameAr, pattern, QueryExtensions.LikeEscape) || EF.Functions.ILike(x.NameEn, pattern, QueryExtensions.LikeEscape));
        }
        return source.OrderBy(x => x.NameEn).ThenBy(x => x.Id)
            .Select(x => new TenantDto(x.Id, x.NameAr, x.NameEn, x.Status, x.ServicingOrganizationId, x.ContactEmail, x.ContactPhone))
            .ToPageAsync(query, ct);
    }

    public async Task<TenantDetailsDto> GetAsync(Guid id, CancellationToken ct) =>
        await db.Tenants.AsNoTracking().Where(x => x.Id == id).Select(x => new TenantDetailsDto(
            x.Id, x.NameAr, x.NameEn, x.Status, x.ServicingOrganizationId, null, x.CommercialRegistrationNumber, x.TaxNumber, x.ContactEmail, x.ContactPhone,
            x.Memberships.Select(m => new TenantMemberDto(m.UserId, m.Role, null)).ToList(), x.Version)).SingleOrDefaultAsync(ct)
            ?? throw new NotFoundException(TenantErrorCodes.NotFound);
}
