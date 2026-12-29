using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Account.Queries.GetMe;

internal sealed class GetMeQueryHandler(IAccountProfileReader profiles, IOrganizationDirectory organizations, ICurrentUserService currentUser)
    : IQueryHandler<GetMeQuery, BaseResponse<MeResponse>>
{
    public async Task<BaseResponse<MeResponse>> Handle(GetMeQuery request, CancellationToken ct)
    {
        var me = await profiles.GetAsync(currentUser.RequireUserId(), ct);
        var covered = await organizations.ExpandToBranchesAsync([.. me.OrganizationPermissions.Select(x => x.OrganizationId)], ct);
        // Roles held in a company add to those held in its branches.
        var everywhere = me.OrganizationPermissions
            .SelectMany(x => covered[x.OrganizationId], (x, organization) => (Organization: organization, x.Permissions))
            .GroupBy(x => x.Organization, x => x.Permissions)
            .Select(x => new OrganizationPermissionsDto(x.Key, [.. x.SelectMany(p => p).Distinct()]));
        return Response.Success(me with { OrganizationPermissions = [.. everywhere] });
    }
}
