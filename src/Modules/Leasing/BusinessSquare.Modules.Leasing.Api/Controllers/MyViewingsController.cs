using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Leasing.Api.Requests;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.CancelMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordMyViewingOutcome;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.GetMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyViewings;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Leasing.Api.Controllers;

/// <summary>For employees who see only the viewings they do and those of their own requests.</summary>
[Route("api/v1/my-viewings")]
public sealed class MyViewingsController : ApiControllerBase
{
    [EndpointSummary("List the signed-in employee's viewings of some days, at most a month")]
    [HttpGet, Authorize(Permissions.Viewings.ManageOwn)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<ViewingDto>>>> List([FromQuery] ListMyViewingsQuery query) => Send(query);

    [EndpointSummary("Get one of the signed-in employee's viewings")]
    [HttpGet("{id:guid}"), Authorize(Permissions.Viewings.ManageOwn)]
    public Task<ActionResult<BaseResponse<ViewingDto>>> Get(Guid id) => Send(new GetMyViewingQuery(id));

    [EndpointSummary("Change the time of an own viewing")]
    [HttpPut("{id:guid}/appointment"), Authorize(Permissions.Viewings.ManageOwn)]
    public Task<ActionResult<BaseResponse<bool>>> Reschedule(Guid id, RescheduleMyViewingRequest r) => Send(new RescheduleMyViewingCommand(id, r.StartsAt, r.Version));

    [EndpointSummary("Cancel an own viewing")]
    [HttpPut("{id:guid}/cancellation"), Authorize(Permissions.Viewings.ManageOwn)]
    public Task<ActionResult<BaseResponse<bool>>> Cancel(Guid id, CancelViewingRequest r) => Send(new CancelMyViewingCommand(id, r.Version));

    [EndpointSummary("Record what came of an own viewing; it cannot be changed afterwards")]
    [HttpPut("{id:guid}/outcome"), Authorize(Permissions.Viewings.ManageOwn)]
    public Task<ActionResult<BaseResponse<bool>>> RecordOutcome(Guid id, RecordViewingOutcomeRequest r) => Send(new RecordMyViewingOutcomeCommand(id, r.Outcome, r.Version));
}
