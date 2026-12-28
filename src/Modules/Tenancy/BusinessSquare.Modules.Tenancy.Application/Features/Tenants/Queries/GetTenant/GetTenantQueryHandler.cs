using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.GetTenant;

internal sealed class GetTenantQueryHandler(ITenantReader tenants) : IQueryHandler<GetTenantQuery, BaseResponse<TenantDetailsDto>>
{
    public async Task<BaseResponse<TenantDetailsDto>> Handle(GetTenantQuery request, CancellationToken ct) =>
        Response.Success(await tenants.GetAsync(request.Id, ct));
}
