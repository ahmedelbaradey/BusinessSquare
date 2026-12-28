using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;

namespace BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.RemoveTenantMember;

internal sealed class RemoveTenantMemberCommandHandler(ITenantMembershipWriter memberships) : ICommandHandler<RemoveTenantMemberCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(RemoveTenantMemberCommand request, CancellationToken ct)
    {
        await memberships.RemoveAsync(request.TenantId, request.UserId, ct);
        return Response.Success(true);
    }
}
