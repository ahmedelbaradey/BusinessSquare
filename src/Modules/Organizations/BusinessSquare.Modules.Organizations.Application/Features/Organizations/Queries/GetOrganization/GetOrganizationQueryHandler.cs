using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Organizations.Application.Abstractions;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Dtos;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.GetOrganization;

internal sealed class GetOrganizationQueryHandler(IOrganizationReader organizations) : IQueryHandler<GetOrganizationQuery, BaseResponse<OrganizationDto>>
{
    public async Task<BaseResponse<OrganizationDto>> Handle(GetOrganizationQuery request, CancellationToken ct) =>
        Response.Success(await organizations.GetAsync(request.Id, ct));
}
