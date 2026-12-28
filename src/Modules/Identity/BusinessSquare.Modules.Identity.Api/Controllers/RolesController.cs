using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Identity.Api.Requests;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.CreateRole;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.DeleteRole;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.SetRolePermissions;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Queries.ListRoles;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Identity.Api.Controllers;

[Route("api/v1/roles"), Authorize(Policies.SuperAdminOnly)]
public sealed class RolesController : ApiControllerBase
{
    [EndpointSummary("List roles with their permissions")]
    [HttpGet]
    public Task<ActionResult<BaseResponse<IReadOnlyList<RoleDto>>>> List() => Send(new ListRolesQuery());

    [EndpointSummary("Create a role")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost]
    public Task<ActionResult<BaseResponse<Guid>>> Create(CreateRoleCommand command) => Send(command);

    [EndpointSummary("Replace a role's permissions")]
    [HttpPut("{id:guid}/permissions")]
    public Task<ActionResult<BaseResponse<bool>>> SetPermissions(Guid id, SetPermissionsRequest request) =>
        Send(new SetRolePermissionsCommand(id, request.Permissions));

    [EndpointSummary("Delete a role that nobody holds")]
    [HttpDelete("{id:guid}")]
    public Task<ActionResult<BaseResponse<bool>>> Delete(Guid id) => Send(new DeleteRoleCommand(id));
}
