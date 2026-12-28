using BusinessSquare.Modules.Inventory.Api.Controllers;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.DeleteUnitMedia;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.UploadUnitMedia;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Queries.DownloadUnitMedia;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Http;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class UnitMediaControllerTests : ControllerTests<UnitMediaController>
{
    [Fact]
    public Task UploadMedia()
    {
        var content = new MemoryStream([1, 2, 3]);
        var file = Substitute.For<IFormFile>();
        file.FileName.Returns("plan.pdf");
        file.OpenReadStream().Returns(content);
        return Sends(new UploadUnitMediaCommand(Id, UnitMediaKind.FloorPlan, "plan.pdf", content), Permissions.Units.Edit, x => x.UploadMedia(Id, UnitMediaKind.FloorPlan, file));
    }

    [Fact]
    public Task DownloadMedia() => Sends(new DownloadUnitMediaQuery(Id, ChildId), Permissions.Units.View, x => x.DownloadMedia(Id, ChildId));

    [Fact]
    public Task DeleteMedia() => Sends(new DeleteUnitMediaCommand(Id, ChildId), Permissions.Units.Edit, x => x.DeleteMedia(Id, ChildId));
}
