using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserMemberships;

internal sealed class SetUserMembershipsCommandHandler(IUserMembershipAssigner memberships, IOrganizationDirectory organizations)
    : ICommandHandler<SetUserMembershipsCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(SetUserMembershipsCommand request, CancellationToken ct)
    {
        await organizations.EnsureActiveAsync(request.OrganizationIds, ct);
        await memberships.SetAsync(request.Id, request.OrganizationIds, ct);
        return Response.Success(true);
    }
}
