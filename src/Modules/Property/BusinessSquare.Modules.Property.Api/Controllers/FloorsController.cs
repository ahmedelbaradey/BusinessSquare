using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Properties.Api.Requests;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.AddFloor;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.DeleteFloor;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.UpdateFloor;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Properties.Api.Controllers;

[Route("api/v1/properties")]
public sealed class FloorsController : ApiControllerBase
{
    [EndpointSummary("Add a floor to a building")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost("{id:guid}/buildings/{buildingId:guid}/floors"), Authorize(Permissions.Properties.Edit)]
    public Task<ActionResult<BaseResponse<Guid>>> AddFloor(Guid id, Guid buildingId, AddFloorRequest r) =>
        Send(new AddFloorCommand(id, buildingId, r.Number, r.GrossAreaSqm));

    [EndpointSummary("Edit a floor")]
    [HttpPut("{id:guid}/floors/{floorId:guid}"), Authorize(Permissions.Properties.Edit)]
    public Task<ActionResult<BaseResponse<bool>>> UpdateFloor(Guid id, Guid floorId, UpdateFloorRequest r) =>
        Send(new UpdateFloorCommand(id, floorId, r.GrossAreaSqm, r.Version));

    [EndpointSummary("Delete a floor without units")]
    [HttpDelete("{id:guid}/floors/{floorId:guid}"), Authorize(Permissions.Properties.Edit)]
    public Task<ActionResult<BaseResponse<bool>>> DeleteFloor(Guid id, Guid floorId) => Send(new DeleteFloorCommand(id, floorId));
}
