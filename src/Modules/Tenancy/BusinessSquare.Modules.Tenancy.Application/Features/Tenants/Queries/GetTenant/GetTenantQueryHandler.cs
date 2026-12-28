using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.GetTenant;

internal sealed class GetTenantQueryHandler(ITenantReader tenants, IOrganizationDirectory organizations, IUserDirectory users)
    : IQueryHandler<GetTenantQuery, BaseResponse<TenantDetailsDto>>
{
    public async Task<BaseResponse<TenantDetailsDto>> Handle(GetTenantQuery request, CancellationToken ct)
    {
        var tenant = await tenants.GetAsync(request.Id, ct);
        var names = await organizations.GetNamesAsync([tenant.ServicingOrganizationId], ct);
        var profiles = await users.GetProfilesAsync([.. tenant.Members.Select(x => x.UserId)], ct);
        return Response.Success(tenant with
        {
            ServicingOrganizationName = names.GetValueOrDefault(tenant.ServicingOrganizationId),
            Members = [.. tenant.Members.Select(x => x with { Profile = profiles.GetValueOrDefault(x.UserId) })]
        });
    }
}
