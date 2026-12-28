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
        // The tenant comes first, so someone without access to it cannot find out who has an account.
        await memberships.EnsureTenantExistsAsync(request.TenantId, ct);
        var userId = await users.FindByEmailAsync(request.Email, ct) ?? throw new NotFoundException(UserErrorCodes.NotFound);
        await memberships.AddAsync(request.TenantId, userId, request.Role, ct);
        return Response.Success(true);
    }
}
