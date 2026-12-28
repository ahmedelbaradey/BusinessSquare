using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Domain;

namespace BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.AddTenantMember;

public sealed record AddTenantMemberCommand(Guid TenantId, string Email, TenantMemberRole Role) : ICommand<BaseResponse<bool>>;
