using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Dtos;

namespace BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Queries.ListTenantMembers;

public sealed record ListTenantMembersQuery(Guid TenantId) : IQuery<BaseResponse<IReadOnlyList<TenantMemberDto>>>;
