using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Tenancy.Api.Requests;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.AddTenantMember;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.RemoveTenantMember;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Dtos;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Queries.ListTenantMembers;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Tenancy.Api.Controllers;

[Route("api/v1/tenants")]
public sealed class TenantMembersController : ApiControllerBase
{
    [EndpointSummary("List who may use the portal for a tenant")]
    [HttpGet("{id:guid}/members"), Authorize(Permissions.PortalUsers.View)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<TenantMemberDto>>>> List(Guid id) => Send(new ListTenantMembersQuery(id));

    [EndpointSummary("Give a user access to a tenant")]
    [HttpPost("{id:guid}/members"), Authorize(Permissions.PortalUsers.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> AddMember(Guid id, AddTenantMemberRequest request) =>
        Send(new AddTenantMemberCommand(id, request.Email, request.Role));

    [EndpointSummary("Remove a user's access to a tenant")]
    [HttpDelete("{id:guid}/members/{userId:guid}"), Authorize(Permissions.PortalUsers.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> RemoveMember(Guid id, Guid userId) => Send(new RemoveTenantMemberCommand(id, userId));
}
