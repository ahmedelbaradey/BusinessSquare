using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.UploadUnitMedia;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.BlockUnit;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeAvailability;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeCommercialStatus;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangePhysicalStatus;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.UpdateUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Common;
using BusinessSquare.Modules.Inventory.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Validators;

public class UnitValidatorTests
{
    [Fact]
    public void UnitDetailsValidator_checks_type_area_capacity_and_delivery_levels()
    {
        Check.Accepts(new UnitDetailsValidator(), Samples.UnitDetails with { AreaSqm = 0.01m, Capacity = null });
        Check.Refuses(new UnitDetailsValidator(), Samples.UnitDetails with { Type = (UnitType)99, AreaSqm = 0, Capacity = 0 }, "Type", "AreaSqm", "Capacity");
        Check.Refuses(new UnitDetailsValidator(), Samples.UnitDetails with { AreaSqm = 10.123m }, "AreaSqm");
        Check.Accepts(new UnitDetailsValidator(), Samples.UnitDetails with { DeliveryLevels = null });
        Check.Refuses(new UnitDetailsValidator(), Samples.UnitDetails with { DeliveryLevels = [DeliveryLevel.Furnished, (DeliveryLevel)99] }, "DeliveryLevels[1]");
    }

    [Fact]
    public void CreateUnitCommandValidator_checks_the_floor_code_and_details()
    {
        Check.Accepts(new CreateUnitCommandValidator(), new CreateUnitCommand(Guid.NewGuid(), "A-101", Samples.UnitDetails));
        Check.Refuses(new CreateUnitCommandValidator(), new CreateUnitCommand(Guid.Empty, "bad code!", Samples.UnitDetails with { AreaSqm = -1 }), "FloorId", "Code", "Details.AreaSqm");
    }

    [Fact]
    public void UpdateUnitCommandValidator_checks_the_floor_and_details()
    {
        Check.Accepts(new UpdateUnitCommandValidator(), new UpdateUnitCommand(Guid.NewGuid(), Guid.NewGuid(), Samples.UnitDetails, 1));
        Check.Refuses(new UpdateUnitCommandValidator(), new UpdateUnitCommand(Guid.NewGuid(), Guid.Empty, null!, 1), "FloorId", "Details");
    }

    [Fact]
    public void ChangePhysicalStatusCommandValidator_knows_the_statuses()
    {
        Check.Accepts(new ChangePhysicalStatusCommandValidator(), new ChangePhysicalStatusCommand(Guid.NewGuid(), PhysicalStatus.Ready, 1));
        Check.Refuses(new ChangePhysicalStatusCommandValidator(), new ChangePhysicalStatusCommand(Guid.NewGuid(), (PhysicalStatus)99, 1), "Status");
    }

    [Fact]
    public void ChangeAvailabilityCommandValidator_knows_the_statuses()
    {
        Check.Accepts(new ChangeAvailabilityCommandValidator(), new ChangeAvailabilityCommand(Guid.NewGuid(), AvailabilityStatus.Open, 1));
        Check.Refuses(new ChangeAvailabilityCommandValidator(), new ChangeAvailabilityCommand(Guid.NewGuid(), (AvailabilityStatus)99, 1), "Status");
    }

    [Fact]
    public void BlockUnitCommandValidator_wants_a_reason_and_an_end_date()
    {
        var command = new BlockUnitCommand(Guid.NewGuid(), "Works", Samples.Day, 1);
        Check.Accepts(new BlockUnitCommandValidator(), command);
        Check.Refuses(new BlockUnitCommandValidator(), command with { Reason = " ", Until = default }, "Reason", "Until");
        Check.Refuses(new BlockUnitCommandValidator(), command with { Reason = Samples.TooLong }, "Reason");
    }

    [Fact]
    public void ChangeCommercialStatusCommandValidator_knows_the_statuses()
    {
        Check.Accepts(new ChangeCommercialStatusCommandValidator(), new ChangeCommercialStatusCommand(Guid.NewGuid(), CommercialStatus.Signed, 1));
        Check.Refuses(new ChangeCommercialStatusCommandValidator(), new ChangeCommercialStatusCommand(Guid.NewGuid(), (CommercialStatus)99, 1), "Status");
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(10 * 1024 * 1024, true)]
    [InlineData(0, false)]
    [InlineData(10 * 1024 * 1024 + 1, false)]
    public void UploadUnitMediaCommandValidator_limits_the_size(long size, bool accepted)
    {
        using var content = new MemoryStream();
        content.SetLength(size);
        Check.Refuses(new UploadUnitMediaCommandValidator(), new UploadUnitMediaCommand(Guid.NewGuid(), UnitMediaKind.Image, "a.png", content), accepted ? [] : ["File"]);
    }
}
