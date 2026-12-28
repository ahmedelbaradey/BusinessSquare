using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.GetTenant;

public sealed record GetTenantQuery(Guid Id) : IQuery<BaseResponse<TenantDetailsDto>>;
