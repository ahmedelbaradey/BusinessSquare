using BusinessSquare.Modules.Identity.Api.Controllers;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Commands.SignOutOtherSessions;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Queries.GetMySessions;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class SessionsControllerTests : ControllerTests<SessionsController>
{
    [Fact]
    public Task Sessions() => Sends(new GetMySessionsQuery(), SignedIn, x => x.Sessions());

    [Fact]
    public Task SignOutOthers() => Sends(new SignOutOtherSessionsCommand(), SignedIn, x => x.SignOutOthers());
}
