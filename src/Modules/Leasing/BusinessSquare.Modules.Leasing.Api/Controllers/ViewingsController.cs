using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Leasing.Api.Requests;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.CancelViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordViewingOutcome;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.GetViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewings;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Leasing.Api.Controllers;

[Route("api/v1/viewings")]
public sealed class ViewingsController : ApiControllerBase
{
    [EndpointSummary("List the viewings of some days, at most a month")]
    [HttpGet, Authorize(Permissions.Viewings.View)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<ViewingDto>>>> List([FromQuery] ListViewingsQuery query) => Send(query);

    [EndpointSummary("Get a viewing with how to reach the visitor")]
    [HttpGet("{id:guid}"), Authorize(Permissions.Viewings.View)]
    public Task<ActionResult<BaseResponse<ViewingDto>>> Get(Guid id) => Send(new GetViewingQuery(id));

    [EndpointSummary("Change the time of a viewing or who shows the unit")]
    [HttpPut("{id:guid}/appointment"), Authorize(Permissions.Viewings.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> Reschedule(Guid id, RescheduleViewingRequest r) => Send(new RescheduleViewingCommand(id, r.StartsAt, r.EmployeeId, r.Version));

    [EndpointSummary("Cancel a viewing")]
    [HttpPut("{id:guid}/cancellation"), Authorize(Permissions.Viewings.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> Cancel(Guid id, CancelViewingRequest r) => Send(new CancelViewingCommand(id, r.Version));

    [EndpointSummary("Record what came of a viewing; it cannot be changed afterwards")]
    [HttpPut("{id:guid}/outcome"), Authorize(Permissions.Viewings.Manage)]
    public Task<ActionResult<BaseResponse<bool>>> RecordOutcome(Guid id, RecordViewingOutcomeRequest r) => Send(new RecordViewingOutcomeCommand(id, r.Outcome, r.Version));
}
