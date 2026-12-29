using BusinessSquare.Modules.Inventory.Api.Controllers;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.DownloadPublicUnitMedia;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.GetPublicUnit;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicCities;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicUnits;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class PublicUnitsControllerTests : ControllerTests<PublicUnitsController>
{
    [Fact]
    public Task List() => Sends(new ListPublicUnitsQuery(City: "Cairo"), Anyone, x => x.List(new ListPublicUnitsQuery(1, 20, null, "Cairo", null, null, null, null)));

    [Fact]
    public Task Get() => Sends(new GetPublicUnitQuery(Id), Anyone, x => x.Get(Id));

    [Fact]
    public Task DownloadMedia() => Sends(new DownloadPublicUnitMediaQuery(Id, ChildId), Anyone, x => x.DownloadMedia(Id, ChildId));

    [Fact]
    public Task ListCities() => Sends(new ListPublicCitiesQuery(), Anyone, x => x.ListCities());
}
