using BusinessSquare.Modules.Leasing.Api.Controllers;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class ViewingRequestsControllerTests : ControllerTests<ViewingRequestsController>
{
    [Fact]
    public Task Create() => Sends(Samples.ViewingRequest, Anyone, x => x.Create(Samples.ViewingRequest));
}
