using BusinessSquare.Modules.Identity.Api.Controllers;
using BusinessSquare.Modules.Identity.Api.Requests;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.RefreshToken;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignIn;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignOut;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class AuthenticationControllerTests : ControllerTests<AuthenticationController>
{
    [Fact]
    public Task SignIn() => Sends(
        new SignInCommand("sara@example.com", "secret", new ClientInfo("127.0.0.1", "unit-test")), Anyone,
        x => x.SignIn(new SignInRequest("sara@example.com", "secret")));

    [Fact]
    public Task Refresh()
    {
        var command = new RefreshTokenCommand("token");
        return Sends(command, Anyone, x => x.Refresh(command));
    }

    [Fact]
    public Task SignOutCurrent() => Sends(new SignOutCommand(), SignedIn, x => x.SignOutCurrent());
}
