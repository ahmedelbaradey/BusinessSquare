using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Queries.ListUsers;

public sealed record ListUsersQuery(int Page = 1, int PageSize = 20, string? Search = null) : IPagedQuery, IQuery<BaseResponse<PaginatedResult<UserDto>>>;
