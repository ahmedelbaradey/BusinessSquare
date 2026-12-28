using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.ListTenants;

namespace BusinessSquare.Modules.Tenancy.Application.Abstractions;

public interface ITenantReader
{
    Task<PaginatedResult<TenantDto>> ListAsync(ListTenantsQuery query, CancellationToken ct);
    Task<TenantDetailsDto> GetAsync(Guid id, CancellationToken ct);
}
