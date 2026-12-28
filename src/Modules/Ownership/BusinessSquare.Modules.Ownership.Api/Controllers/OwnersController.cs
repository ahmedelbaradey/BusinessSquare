using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Ownership.Api.Requests;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.CreateOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.UpdateOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.GetOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.ListOwners;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Ownership.Api.Controllers;

[Route("api/v1/owners")]
public sealed class OwnersController : ApiControllerBase
{
    [HttpGet, Authorize(Permissions.Owners.View)]
    public Task<ActionResult<BaseResponse<PaginatedResult<OwnerDto>>>> List([FromQuery] ListOwnersQuery query) => Send(query);

    [HttpGet("{id:guid}"), Authorize(Permissions.Owners.View)]
    public Task<ActionResult<BaseResponse<OwnerDto>>> Get(Guid id) => Send(new GetOwnerQuery(id));

    [HttpPost, Authorize(Permissions.Owners.Manage)]
    public Task<ActionResult<BaseResponse<Guid>>> Create(CreateOwnerCommand command) => Send(command);

    [HttpPut("{id:guid}"), Authorize(Permissions.Owners.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> Update(Guid id, UpdateOwnerRequest r) => Send(new UpdateOwnerCommand(id, r.Details, r.Version));
}
