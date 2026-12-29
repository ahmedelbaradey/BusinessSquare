using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListPropertyNames;

public sealed record ListPropertyNamesQuery(int Page = 1, int PageSize = 20, string? Search = null, Guid? PropertyId = null)
    : IPagedQuery, IQuery<BaseResponse<PaginatedResult<PropertyNameDto>>>;
