using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Queries.ListRoles;

internal sealed class ListRolesQueryHandler(IRoleReader roles) : IQueryHandler<ListRolesQuery, BaseResponse<IReadOnlyList<RoleDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<RoleDto>>> Handle(ListRolesQuery request, CancellationToken ct) =>
        Response.Success(await roles.ListAsync(ct));
}
