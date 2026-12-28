using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Commands.SignOutOtherSessions;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Queries.GetMySessions;
using Microsoft.AspNetCore.Mvc;

namespace BusinessSquare.Modules.Identity.Api.Controllers;

[Route("api/v1/auth")]
public sealed class SessionsController : ApiControllerBase
{
    [HttpGet("sessions")]
    public Task<ActionResult<BaseResponse<IReadOnlyList<SessionDto>>>> Sessions() => Send(new GetMySessionsQuery());

    [HttpPost("sessions/sign-out-others")]
    public Task<ActionResult<BaseResponse<bool>>> SignOutOthers() => Send(new SignOutOtherSessionsCommand());
}
