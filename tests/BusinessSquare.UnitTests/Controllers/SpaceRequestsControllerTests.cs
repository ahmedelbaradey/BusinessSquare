using BusinessSquare.Modules.Leasing.Api.Controllers;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class SpaceRequestsControllerTests : ControllerTests<SpaceRequestsController>
{
    [Fact]
    public Task Create() => Sends(Samples.SpaceRequest, Anyone, x => x.Create(Samples.SpaceRequest));
}
