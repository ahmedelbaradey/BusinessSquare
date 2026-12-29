using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Identity.Api.Requests;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserStatus;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.UpdateUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.GetUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.ListUsers;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Identity.Api.Controllers;

[Route("api/v1/users")]
public sealed class UsersController : ApiControllerBase
{
    [EndpointSummary("Search users")]
    [HttpGet, Authorize(Permissions.Users.View)]
    public Task<ActionResult<BaseResponse<PaginatedResult<UserDto>>>> List([FromQuery] ListUsersQuery query) => Send(query);

    [EndpointSummary("Get a user")]
    [HttpGet("{id:guid}"), Authorize(Permissions.Users.View)]
    public Task<ActionResult<BaseResponse<UserDetailsDto>>> Get(Guid id) => Send(new GetUserQuery(id));

    [EndpointSummary("Create a user")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost, Authorize(Policies.SuperAdminOnly)]
    public Task<ActionResult<BaseResponse<Guid>>> Create(CreateUserCommand command) => Send(command);

    [EndpointSummary("Edit a user's name, phone and language")]
    [HttpPut("{id:guid}"), Authorize(Policies.SuperAdminOnly)]
    public Task<ActionResult<BaseResponse<bool>>> Update(Guid id, UpdateUserRequest request) =>
        Send(new UpdateUserCommand(id, request.FullName, request.PhoneNumber, request.PreferredLanguage));

    [EndpointSummary("Replace a user's roles in companies and branches")]
    [HttpPut("{id:guid}/roles"), Authorize(Policies.SuperAdminOnly)]
    public Task<ActionResult<BaseResponse<bool>>> SetRoles(Guid id, SetRolesRequest request) =>
        Send(new SetUserRolesCommand(id, request.Roles, request.OrganizationRoles));

    [EndpointSummary("Suspend or reactivate a user")]
    [HttpPut("{id:guid}/status"), Authorize(Policies.SuperAdminOnly)]
    public Task<ActionResult<BaseResponse<bool>>> SetStatus(Guid id, SetStatusRequest request) =>
        Send(new SetUserStatusCommand(id, request.Status, request.Reason));
}
