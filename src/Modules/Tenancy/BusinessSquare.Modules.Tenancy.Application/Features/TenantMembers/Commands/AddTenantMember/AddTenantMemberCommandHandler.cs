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
        if (!await users.ExistsAsync(request.UserId, ct)) throw new NotFoundException(UserErrorCodes.NotFound);
        await memberships.AddAsync(request.TenantId, request.UserId, request.Role, ct);
        return Response.Success(true);
    }
}
