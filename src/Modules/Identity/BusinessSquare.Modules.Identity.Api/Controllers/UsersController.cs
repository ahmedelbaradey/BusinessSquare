using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Identity.Api.Requests;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserMemberships;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserStatus;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.GetUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.ListUsers;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Identity.Api.Controllers;

[Route("api/v1/users"), Authorize(Policies.SuperAdminOnly)]
public sealed class UsersController : ApiControllerBase
{
    [HttpGet]
    public Task<ActionResult<BaseResponse<PaginatedResult<UserDto>>>> List([FromQuery] ListUsersQuery query) => Send(query);

    [HttpGet("{id:guid}")]
    public Task<ActionResult<BaseResponse<UserDto>>> Get(Guid id) => Send(new GetUserQuery(id));

    [HttpPost]
    public Task<ActionResult<BaseResponse<Guid>>> Create(CreateUserCommand command) => Send(command);

    [HttpPut("{id:guid}/roles")]
    public Task<ActionResult<BaseResponse<bool>>> SetRoles(Guid id, SetRolesRequest request) => Send(new SetUserRolesCommand(id, request.Roles));

    [HttpPut("{id:guid}/memberships")]
    public Task<ActionResult<BaseResponse<bool>>> SetMemberships(Guid id, SetMembershipsRequest request) =>
        Send(new SetUserMembershipsCommand(id, request.OrganizationIds));

    [HttpPut("{id:guid}/status")]
    public Task<ActionResult<BaseResponse<bool>>> SetStatus(Guid id, SetStatusRequest request) =>
        Send(new SetUserStatusCommand(id, request.Status, request.Reason));
}
