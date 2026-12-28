using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Ownership.Api.Requests;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.AssignOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.EndOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Queries.ListPropertyOwnerships;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Ownership.Api.Controllers;

[Route("api/v1/properties/{propertyId:guid}")]
public sealed class PropertyOwnershipsController : ApiControllerBase
{
    [HttpGet("ownerships"), Authorize(Permissions.Owners.View)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<PropertyOwnershipDto>>>> ListOwnerships(Guid propertyId) => Send(new ListPropertyOwnershipsQuery(propertyId));

    [HttpPost("ownerships"), Authorize(Permissions.Owners.Manage)]
    public Task<ActionResult<BaseResponse<Guid>>> Assign(Guid propertyId, AssignOwnershipRequest r) =>
        Send(new AssignOwnershipCommand(propertyId, r.OwnerId, r.SharePercentage, r.EffectiveFrom, r.EffectiveTo));

    [HttpPost("ownerships/{ownershipId:guid}/end"), Authorize(Permissions.Owners.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> End(Guid propertyId, Guid ownershipId, EndOwnershipRequest r) =>
        Send(new EndOwnershipCommand(propertyId, ownershipId, r.LastDay, r.Version));
}
