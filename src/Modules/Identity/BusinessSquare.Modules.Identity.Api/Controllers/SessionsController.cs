using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Commands.SignOutOtherSessions;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Queries.GetMySessions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Identity.Api.Controllers;

[Route("api/v1/auth")]
public sealed class SessionsController : ApiControllerBase
{
    [EndpointSummary("List your active sessions")]
    [HttpGet("sessions")]
    public Task<ActionResult<BaseResponse<IReadOnlyList<SessionDto>>>> Sessions() => Send(new GetMySessionsQuery());

    [EndpointSummary("End all your other sessions")]
    [HttpPost("sessions/sign-out-others")]
    public Task<ActionResult<BaseResponse<bool>>> SignOutOthers() => Send(new SignOutOtherSessionsCommand());
}
