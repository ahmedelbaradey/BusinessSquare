using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.ListTenants;

public sealed record ListTenantsQuery(int Page = 1, int PageSize = 20, string? Search = null)
    : IPagedQuery, IQuery<BaseResponse<PaginatedResult<TenantDto>>>;
