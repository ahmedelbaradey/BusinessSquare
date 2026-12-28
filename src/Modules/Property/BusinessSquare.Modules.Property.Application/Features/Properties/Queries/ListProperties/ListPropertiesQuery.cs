using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;
using BusinessSquare.Modules.Properties.Domain;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListProperties;

public sealed record ListPropertiesQuery(
    int Page = 1, int PageSize = 20, string? Search = null, OperatingModel? OperatingModel = null, Guid? OrganizationId = null, bool? IsActive = null)
    : IPagedQuery, IQuery<BaseResponse<PaginatedResult<PropertyListItemDto>>>;
