using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.GetMyLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListMyLeads;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Leasing.Api.Controllers;

/// <summary>For employees who see only the requests assigned to them.</summary>
[Route("api/v1/my-leads")]
public sealed class MyLeadsController : ApiControllerBase
{
    [EndpointSummary("Search the requests assigned to the signed-in employee")]
    [HttpGet, Authorize(Permissions.Leads.ViewOwn)]
    public Task<ActionResult<BaseResponse<PaginatedResult<LeadListItemDto>>>> List([FromQuery] ListMyLeadsQuery query) => Send(query);

    [EndpointSummary("Get a request assigned to the signed-in employee")]
    [HttpGet("{id:guid}"), Authorize(Permissions.Leads.ViewOwn)]
    public Task<ActionResult<BaseResponse<LeadDto>>> Get(Guid id) => Send(new GetMyLeadQuery(id));
}
