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
        var names = await organizations.GetNamesAsync([.. user.OrganizationRoles.Select(x => x.OrganizationId)], ct);
        return Response.Success(user with
        {
            OrganizationRoles = [.. user.OrganizationRoles.Select(x => x with { OrganizationName = names.GetValueOrDefault(x.OrganizationId) })]
        });
    }
}
