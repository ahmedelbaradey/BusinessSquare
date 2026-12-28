using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Identity.Application.Features.Account.Commands.ChangePassword;
using BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Account.Queries.GetMe;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BusinessSquare.Modules.Identity.Api.Controllers;

[Route("api/v1/auth")]
public sealed class AccountController : ApiControllerBase
{
    [EndpointSummary("Your profile, roles, permissions and organizations")]
    [HttpGet("me")]
    public Task<ActionResult<BaseResponse<MeResponse>>> Me() => Send(new GetMeQuery());

    [EndpointSummary("Change your password and sign out your other devices")]
    [EnableRateLimiting(AuthenticationController.RateLimitPolicy), HttpPost("change-password")]
    public Task<ActionResult<BaseResponse<bool>>> ChangePassword(ChangePasswordCommand command) => Send(command);
}
