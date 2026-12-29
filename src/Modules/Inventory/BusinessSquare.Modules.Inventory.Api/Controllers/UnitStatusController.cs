using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Inventory.Api.Requests;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.BlockUnit;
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
    [EndpointSummary("Record whether a unit is ready, under maintenance or awaiting inspection")]
    [HttpPut("{id:guid}/physical-status"), Authorize(Permissions.Units.ChangeCondition)]
    public Task<ActionResult<BaseResponse<bool>>> ChangePhysicalStatus(Guid id, ChangePhysicalStatusRequest r) => Send(new ChangePhysicalStatusCommand(id, r.Status, r.Version));

    [EndpointSummary("Open a unit for leasing or take it off the market")]
    [HttpPut("{id:guid}/availability"), Authorize(Permissions.Units.ChangeAvailability)]
    public Task<ActionResult<BaseResponse<bool>>> ChangeAvailability(Guid id, ChangeAvailabilityRequest r) => Send(new ChangeAvailabilityCommand(id, r.Status, r.Version));

    [EndpointSummary("Block a unit until a date, with a reason")]
    [HttpPost("{id:guid}/block"), Authorize(Permissions.Units.ChangeAvailability)]
    public Task<ActionResult<BaseResponse<bool>>> Block(Guid id, BlockUnitRequest r) => Send(new BlockUnitCommand(id, r.Reason, r.Until, r.Version));

    [EndpointSummary("Record that a unit is reserved, signed, occupied or vacant again")]
    [HttpPut("{id:guid}/commercial-status"), Authorize(Permissions.Units.ChangeAvailability)]
    public Task<ActionResult<BaseResponse<bool>>> ChangeCommercialStatus(Guid id, ChangeCommercialStatusRequest r) => Send(new ChangeCommercialStatusCommand(id, r.Status, r.Version));

    [EndpointSummary("Publish a unit that is ready, open and vacant and has an image")]
    [HttpPost("{id:guid}/publish"), Authorize(Permissions.Units.Publish)]
    public Task<ActionResult<BaseResponse<bool>>> Publish(Guid id, PublicationRequest r) => Send(new PublishUnitCommand(id, r.Version));

    [EndpointSummary("Withdraw a published unit")]
    [HttpPost("{id:guid}/unpublish"), Authorize(Permissions.Units.Publish)]
    public Task<ActionResult<BaseResponse<bool>>> Unpublish(Guid id, PublicationRequest r) => Send(new UnpublishUnitCommand(id, r.Version));
}
