using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BusinessSquare.Modules.Leasing.Api.Controllers;

[Route("api/v1/public/viewing-requests")]
public sealed class ViewingRequestsController : ApiControllerBase
{
    public const string RateLimitPolicy = "visitor-requests";

    [EndpointSummary("Ask to see a published unit; answers with a reference number")]
    [ProducesResponseType<BaseResponse<string>>(StatusCodes.Status201Created)]
    [AllowAnonymous, EnableRateLimiting(RateLimitPolicy), HttpPost]
    public Task<ActionResult<BaseResponse<string>>> Create(RequestViewingCommand command) => Send(command);
}
