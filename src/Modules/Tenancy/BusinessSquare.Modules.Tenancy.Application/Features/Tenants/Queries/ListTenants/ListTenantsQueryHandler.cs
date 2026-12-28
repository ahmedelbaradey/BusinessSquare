using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.ListTenants;

internal sealed class ListTenantsQueryHandler(ITenantReader tenants) : IQueryHandler<ListTenantsQuery, BaseResponse<PaginatedResult<TenantDto>>>
{
    public async Task<BaseResponse<PaginatedResult<TenantDto>>> Handle(ListTenantsQuery request, CancellationToken ct) =>
        Response.Success(await tenants.ListAsync(request, ct));
}
