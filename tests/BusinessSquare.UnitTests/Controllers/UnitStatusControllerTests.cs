using BusinessSquare.Modules.Inventory.Api.Controllers;
using BusinessSquare.Modules.Inventory.Api.Requests;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.BlockUnit;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeAvailability;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeCommercialStatus;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangePhysicalStatus;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.PublishUnit;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.UnpublishUnit;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class UnitStatusControllerTests : ControllerTests<UnitStatusController>
{
    [Fact]
    public Task ChangePhysicalStatus() => Sends(
        new ChangePhysicalStatusCommand(Id, PhysicalStatus.Ready, Version), Permissions.Units.ChangeCondition,
        x => x.ChangePhysicalStatus(Id, new ChangePhysicalStatusRequest(PhysicalStatus.Ready, Version)));

    [Fact]
    public Task ChangeAvailability() => Sends(
        new ChangeAvailabilityCommand(Id, AvailabilityStatus.OffMarket, Version), Permissions.Units.ChangeAvailability,
        x => x.ChangeAvailability(Id, new ChangeAvailabilityRequest(AvailabilityStatus.OffMarket, Version)));

    [Fact]
    public Task Block() => Sends(
        new BlockUnitCommand(Id, "Works", Samples.Day, Version), Permissions.Units.ChangeAvailability,
        x => x.Block(Id, new BlockUnitRequest("Works", Samples.Day, Version)));

    [Fact]
    public Task ChangeCommercialStatus() => Sends(
        new ChangeCommercialStatusCommand(Id, CommercialStatus.Signed, Version), Permissions.Units.ChangeAvailability,
        x => x.ChangeCommercialStatus(Id, new ChangeCommercialStatusRequest(CommercialStatus.Signed, Version)));

    [Fact]
    public Task Publish() => Sends(new PublishUnitCommand(Id, Version), Permissions.Units.Publish, x => x.Publish(Id, new PublicationRequest(Version)));

    [Fact]
    public Task Unpublish() => Sends(new UnpublishUnitCommand(Id, Version), Permissions.Units.Publish, x => x.Unpublish(Id, new PublicationRequest(Version)));
}
