using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Leasing.Application.Features.SpaceRequests.Commands.RequestSpace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BusinessSquare.Modules.Leasing.Api.Controllers;

[Route("api/v1/public/space-requests")]
public sealed class SpaceRequestsController : ApiControllerBase
{
    [EndpointSummary("Ask for a space that suits, without naming a unit; answers with a reference number")]
    [ProducesResponseType<BaseResponse<string>>(StatusCodes.Status201Created)]
    [AllowAnonymous, EnableRateLimiting(VisitorRateLimit.Policy), HttpPost]
    public Task<ActionResult<BaseResponse<string>>> Create(RequestSpaceCommand command) => Send(command);
}
