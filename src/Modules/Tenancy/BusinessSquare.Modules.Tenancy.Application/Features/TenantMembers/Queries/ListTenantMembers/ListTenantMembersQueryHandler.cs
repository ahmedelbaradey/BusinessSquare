using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Queries.ListTenantMembers;

internal sealed class ListTenantMembersQueryHandler(ITenantMemberReader members, IUserDirectory users)
    : IQueryHandler<ListTenantMembersQuery, BaseResponse<IReadOnlyList<TenantMemberDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<TenantMemberDto>>> Handle(ListTenantMembersQuery request, CancellationToken ct)
    {
        var found = await members.ListAsync(request.TenantId, ct);
        var profiles = await users.GetProfilesAsync([.. found.Select(x => x.UserId)], ct);
        return Response.Success<IReadOnlyList<TenantMemberDto>>([.. found.Select(x => x with { Profile = profiles.GetValueOrDefault(x.UserId) })]);
    }
}
