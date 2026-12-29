using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Leasing.Api.Requests;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyLeadViewings;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Leasing.Api.Controllers;

/// <summary>The viewings of a request assigned to the signed-in employee.</summary>
[Route("api/v1/my-leads/{leadId:guid}/viewings")]
public sealed class MyLeadViewingsController : ApiControllerBase
{
    [EndpointSummary("List the viewings of an own request, the latest first")]
    [HttpGet, Authorize(Permissions.Viewings.ManageOwn)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<ViewingDto>>>> List(Guid leadId) => Send(new ListMyLeadViewingsQuery(leadId));

    [EndpointSummary("Plan to show the unit of an own request")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost, Authorize(Permissions.Viewings.ManageOwn)]
    public Task<ActionResult<BaseResponse<Guid>>> Plan(Guid leadId, PlanMyViewingRequest r) => Send(new PlanMyViewingCommand(leadId, r.StartsAt));
}
