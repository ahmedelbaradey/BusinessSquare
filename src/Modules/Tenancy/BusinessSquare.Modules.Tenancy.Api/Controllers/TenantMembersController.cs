using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Tenancy.Api.Requests;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.AddTenantMember;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.RemoveTenantMember;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Tenancy.Api.Controllers;

[Route("api/v1/tenants")]
public sealed class TenantMembersController : ApiControllerBase
{
    [EndpointSummary("Give a user access to a tenant")]
    [HttpPost("{id:guid}/members"), Authorize(Permissions.Tenants.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> AddMember(Guid id, AddTenantMemberRequest request) =>
        Send(new AddTenantMemberCommand(id, request.UserId, request.Role));

    [EndpointSummary("Remove a user's access to a tenant")]
    [HttpDelete("{id:guid}/members/{userId:guid}"), Authorize(Permissions.Tenants.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> RemoveMember(Guid id, Guid userId) => Send(new RemoveTenantMemberCommand(id, userId));
}
