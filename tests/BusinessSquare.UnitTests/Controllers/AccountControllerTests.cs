using BusinessSquare.Modules.Identity.Api.Controllers;
using BusinessSquare.Modules.Identity.Application.Features.Account.Commands.ChangePassword;
using BusinessSquare.Modules.Identity.Application.Features.Account.Queries.GetMe;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class AccountControllerTests : ControllerTests<AccountController>
{
    [Fact]
    public Task Me() => Sends(new GetMeQuery(), SignedIn, x => x.Me());

    [Fact]
    public Task ChangePassword()
    {
        var command = new ChangePasswordCommand("old", "new");
        return Sends(command, SignedIn, x => x.ChangePassword(command));
    }
}
