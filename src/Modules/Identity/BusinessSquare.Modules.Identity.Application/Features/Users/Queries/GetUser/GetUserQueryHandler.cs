using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Queries.GetUser;

internal sealed class GetUserQueryHandler(IUserReader users, IOrganizationDirectory organizations) : IQueryHandler<GetUserQuery, BaseResponse<UserDetailsDto>>
{
    public async Task<BaseResponse<UserDetailsDto>> Handle(GetUserQuery request, CancellationToken ct)
    {
        var user = await users.GetAsync(request.Id, ct);
        var names = await organizations.GetNamesAsync([.. user.Organizations.Select(x => x.Id)], ct);
        return Response.Success(user with { Organizations = [.. user.Organizations.Select(x => x with { Name = names.GetValueOrDefault(x.Id) })] });
    }
}
