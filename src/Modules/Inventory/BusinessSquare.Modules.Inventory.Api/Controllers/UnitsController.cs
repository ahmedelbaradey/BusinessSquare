using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Inventory.Api.Requests;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.DeleteUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.UpdateUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.GetUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.ListUnits;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Inventory.Api.Controllers;

[Route("api/v1/units")]
public sealed class UnitsController : ApiControllerBase
{
    [EndpointSummary("Search and filter units")]
    [HttpGet, Authorize(Permissions.Units.View)]
    public Task<ActionResult<BaseResponse<PaginatedResult<UnitListItemDto>>>> List([FromQuery] ListUnitsQuery query) => Send(query);

    [EndpointSummary("Get a unit with its location, files and allowed next statuses")]
    [HttpGet("{id:guid}"), Authorize(Permissions.Units.View)]
    public Task<ActionResult<BaseResponse<UnitDto>>> Get(Guid id) => Send(new GetUnitQuery(id));

    [EndpointSummary("Create a unit on a floor")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost, Authorize(Permissions.Units.Create)]
    public Task<ActionResult<BaseResponse<Guid>>> Create(CreateUnitCommand command) => Send(command);

    [EndpointSummary("Edit a unit or move it within its property")]
    [HttpPut("{id:guid}"), Authorize(Permissions.Units.Edit)]
    public Task<ActionResult<BaseResponse<bool>>> Update(Guid id, UpdateUnitRequest r) => Send(new UpdateUnitCommand(id, r.FloorId, r.Details, r.Version));

    [EndpointSummary("Delete a unit that is not in use")]
    [HttpDelete("{id:guid}"), Authorize(Permissions.Units.Delete)]
    public Task<ActionResult<BaseResponse<bool>>> Delete(Guid id) => Send(new DeleteUnitCommand(id));
}
