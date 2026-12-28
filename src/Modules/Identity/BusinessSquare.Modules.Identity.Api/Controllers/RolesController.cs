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
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Identity.Api.Controllers;

[Route("api/v1/roles"), Authorize(Policies.SuperAdminOnly)]
public sealed class RolesController : ApiControllerBase
{
    [HttpGet]
    public Task<ActionResult<BaseResponse<IReadOnlyList<RoleDto>>>> List() => Send(new ListRolesQuery());

    [HttpPost]
    public Task<ActionResult<BaseResponse<Guid>>> Create(CreateRoleCommand command) => Send(command);

    [HttpPut("{id:guid}/permissions")]
    public Task<ActionResult<BaseResponse<bool>>> SetPermissions(Guid id, SetPermissionsRequest request) =>
        Send(new SetRolePermissionsCommand(id, request.Permissions));

    [HttpDelete("{id:guid}")]
    public Task<ActionResult<BaseResponse<bool>>> Delete(Guid id) => Send(new DeleteRoleCommand(id));
}
