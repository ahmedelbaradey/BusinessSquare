using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Inventory.Api.Requests;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeAvailability;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeCommercialStatus;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangePhysicalStatus;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.PublishUnit;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.UnpublishUnit;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Inventory.Api.Controllers;

[Route("api/v1/units")]
public sealed class UnitStatusController : ApiControllerBase
{
    [EndpointSummary("Record the fit-out progress of a unit")]
    [HttpPut("{id:guid}/physical-status"), Authorize(Permissions.Units.Edit)]
    public Task<ActionResult<BaseResponse<bool>>> ChangePhysicalStatus(Guid id, ChangePhysicalStatusRequest r) => Send(new ChangePhysicalStatusCommand(id, r.Status, r.Version));

    [EndpointSummary("Change whether a unit is available, reserved or occupied")]
    [HttpPut("{id:guid}/availability"), Authorize(Permissions.Units.Edit)]
    public Task<ActionResult<BaseResponse<bool>>> ChangeAvailability(Guid id, ChangeAvailabilityRequest r) => Send(new ChangeAvailabilityCommand(id, r.Status, r.Version));

    [EndpointSummary("Move a unit through offer, negotiation and lease")]
    [HttpPut("{id:guid}/commercial-status"), Authorize(Permissions.Units.Edit)]
    public Task<ActionResult<BaseResponse<bool>>> ChangeCommercialStatus(Guid id, ChangeCommercialStatusRequest r) => Send(new ChangeCommercialStatusCommand(id, r.Status, r.Version));

    [EndpointSummary("Publish an available, offered unit")]
    [HttpPost("{id:guid}/publish"), Authorize(Permissions.Units.Publish)]
    public Task<ActionResult<BaseResponse<bool>>> Publish(Guid id, PublicationRequest r) => Send(new PublishUnitCommand(id, r.Version));

    [EndpointSummary("Withdraw a published unit")]
    [HttpPost("{id:guid}/unpublish"), Authorize(Permissions.Units.Publish)]
    public Task<ActionResult<BaseResponse<bool>>> Unpublish(Guid id, PublicationRequest r) => Send(new UnpublishUnitCommand(id, r.Version));
}
