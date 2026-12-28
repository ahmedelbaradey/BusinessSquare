using BusinessSquare.Api.Features.Dashboard.Dtos;
using BusinessSquare.Api.Features.Dashboard.Queries.GetDashboardSummary;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Api.Controllers;

[Route("api/v1/dashboard")]
public sealed class DashboardController : ApiControllerBase
{
    [EndpointSummary("Totals and occupancy for the properties you can see")]
    [HttpGet("summary"), Authorize(Permissions.Dashboard.View)]
    public Task<ActionResult<BaseResponse<DashboardSummary>>> Summary() => Send(new GetDashboardSummaryQuery());
}
