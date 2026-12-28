using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Dtos;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.ListOrganizations;

public sealed record ListOrganizationsQuery(int Page = 1, int PageSize = 20, string? Search = null)
    : IPagedQuery, IQuery<BaseResponse<PaginatedResult<OrganizationDto>>>;
