using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.AddTenantMember;

internal sealed class AddTenantMemberCommandHandler(ITenantMembershipWriter memberships, IUserDirectory users) : ICommandHandler<AddTenantMemberCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(AddTenantMemberCommand request, CancellationToken ct)
    {
        // The tenant comes first, so someone without access to it cannot find out which users exist. Nothing is saved if the user does not.
        await memberships.AddAsync(request.TenantId, request.UserId, request.Role, ct);
        if (!await users.ExistsAsync(request.UserId, ct)) throw new NotFoundException(UserErrorCodes.NotFound);
        return Response.Success(true);
    }
}
