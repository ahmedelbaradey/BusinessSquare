using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.ListOwners;

public sealed record ListOwnersQuery(int Page = 1, int PageSize = 20, string? Search = null)
    : IPagedQuery, IQuery<BaseResponse<PaginatedResult<OwnerDto>>>;
