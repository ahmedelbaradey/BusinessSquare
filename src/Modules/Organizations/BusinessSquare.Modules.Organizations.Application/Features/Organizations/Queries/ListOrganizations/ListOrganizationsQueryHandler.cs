using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Organizations.Application.Abstractions;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Dtos;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.ListOrganizations;

internal sealed class ListOrganizationsQueryHandler(IOrganizationReader organizations)
    : IQueryHandler<ListOrganizationsQuery, BaseResponse<PaginatedResult<OrganizationDto>>>
{
    public async Task<BaseResponse<PaginatedResult<OrganizationDto>>> Handle(ListOrganizationsQuery request, CancellationToken ct) =>
        Response.Success(await organizations.ListAsync(request, ct));
}
