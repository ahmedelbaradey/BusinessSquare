using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Leasing.Api.Requests;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListLeadViewings;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewingEmployees;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Leasing.Api.Controllers;

/// <summary>The viewings of one request.</summary>
[Route("api/v1/leads/{leadId:guid}/viewings")]
public sealed class LeadViewingsController : ApiControllerBase
{
    [EndpointSummary("List the viewings of a request, the latest first")]
    [HttpGet, Authorize(Permissions.Viewings.View)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<ViewingDto>>>> List(Guid leadId) => Send(new ListLeadViewingsQuery(leadId));

    [EndpointSummary("List the employees who may show the unit")]
    [HttpGet("employees"), Authorize(Permissions.Viewings.Manage)]
    public Task<ActionResult<BaseResponse<IReadOnlyList<LeadEmployeeDto>>>> ListEmployees(Guid leadId) => Send(new ListViewingEmployeesQuery(leadId));

    [EndpointSummary("Plan a viewing for a request")]
    [ProducesResponseType<BaseResponse<Guid>>(StatusCodes.Status201Created)]
    [HttpPost, Authorize(Permissions.Leads.View), Authorize(Permissions.Viewings.Manage)]
    public Task<ActionResult<BaseResponse<Guid>>> Plan(Guid leadId, PlanViewingRequest r) => Send(new PlanViewingCommand(leadId, r.StartsAt, r.EmployeeId));
}
