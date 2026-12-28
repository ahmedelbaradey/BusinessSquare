using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.RemoveTenantMember;

public sealed record RemoveTenantMemberCommand(Guid TenantId, Guid UserId) : ICommand<BaseResponse<bool>>;
