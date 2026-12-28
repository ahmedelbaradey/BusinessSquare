using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Queries.GetUser;

internal sealed class GetUserQueryHandler(IUserReader users) : IQueryHandler<GetUserQuery, BaseResponse<UserDto>>
{
    public async Task<BaseResponse<UserDto>> Handle(GetUserQuery request, CancellationToken ct) =>
        Response.Success(await users.GetAsync(request.Id, ct));
}
