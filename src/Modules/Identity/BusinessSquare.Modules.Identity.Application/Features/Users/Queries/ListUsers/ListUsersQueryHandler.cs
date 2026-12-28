using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Queries.ListUsers;

internal sealed class ListUsersQueryHandler(IUserReader users) : IQueryHandler<ListUsersQuery, BaseResponse<PaginatedResult<UserDto>>>
{
    public async Task<BaseResponse<PaginatedResult<UserDto>>> Handle(ListUsersQuery request, CancellationToken ct) =>
        Response.Success(await users.ListAsync(request, ct));
}
