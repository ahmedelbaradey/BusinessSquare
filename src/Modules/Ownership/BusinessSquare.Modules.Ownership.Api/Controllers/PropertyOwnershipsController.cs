using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Ownership.Api.Requests;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.AssignOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.EndOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Queries.ListPropertyOwnerships;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Ownership.Api.Controllers;

[Route("api/v1/properties/{propertyId:guid}")]
public sealed class PropertyOwnershipsController : ApiControllerBase
{
    [EndpointSummary("List who owns a property, and since when")]
    [HttpGet("ownerships"), Authorize(Permissions.Agreements.View)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<PropertyOwnershipDto>>>> ListOwnerships(Guid propertyId) => Send(new ListPropertyOwnershipsQuery(propertyId));

    [EndpointSummary("Assign an owner a share of a property")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost("ownerships"), Authorize(Permissions.Agreements.Manage)]
    public Task<ActionResult<BaseResponse<Guid>>> Assign(Guid propertyId, AssignOwnershipRequest r) =>
        Send(new AssignOwnershipCommand(propertyId, r.OwnerId, r.SharePercentage, r.EffectiveFrom, r.EffectiveTo));

    [EndpointSummary("End an ownership on a given day")]
    [HttpPost("ownerships/{ownershipId:guid}/end"), Authorize(Permissions.Agreements.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> End(Guid propertyId, Guid ownershipId, EndOwnershipRequest r) =>
        Send(new EndOwnershipCommand(propertyId, ownershipId, r.LastDay, r.Version));
}
