using System.Globalization;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.BlockUnit;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeAvailability;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeCommercialStatus;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangePhysicalStatus;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.PublishUnit;
using BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.UnpublishUnit;
using BusinessSquare.Modules.Inventory.Domain;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class UnitStatusHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;

    private readonly Unit _unit = Samples.Unit();
    private readonly IUnitStatusChanger _changer = Substitute.For<IUnitStatusChanger>();

    // Applies the change to a real unit, so the test sees which change the handler asked for.
    public UnitStatusHandlerTests() => _changer.ApplyAsync(Id, 7, Arg.Do<Action<Unit>>(change => change(_unit)), Ct).Returns(Task.CompletedTask);

    [Fact]
    public async Task ChangePhysicalStatusCommandHandler_changes_the_physical_status()
    {
        Answer.IsDone(await new ChangePhysicalStatusCommandHandler(_changer).Handle(new ChangePhysicalStatusCommand(Id, PhysicalStatus.Ready, 7), Ct));
        Assert.Equal(PhysicalStatus.Ready, _unit.PhysicalStatus);
    }

    [Fact]
    public async Task ChangeAvailabilityCommandHandler_changes_the_availability()
    {
        Answer.IsDone(await new ChangeAvailabilityCommandHandler(_changer).Handle(new ChangeAvailabilityCommand(Id, AvailabilityStatus.Open, 7), Ct));
        Assert.Equal(AvailabilityStatus.Open, _unit.AvailabilityStatus);
    }

    [Theory]
    [InlineData("2026-06-30T20:59:00Z", true)]  // still 30 June in Cairo, which is three hours ahead in summer
    [InlineData("2026-06-30T21:00:00Z", false)] // 1 July there
    public async Task BlockUnitCommandHandler_goes_by_the_date_in_Egypt(string now, bool accepted)
    {
        var clock = Substitute.For<TimeProvider>();
        clock.GetUtcNow().Returns(DateTimeOffset.Parse(now, CultureInfo.InvariantCulture));
        var block = () => new BlockUnitCommandHandler(_changer, clock).Handle(new BlockUnitCommand(Id, "Works", new DateOnly(2026, 6, 30), 7), Ct);
        if (accepted) Answer.IsDone(await block());
        else Assert.Equal("unit.block_end_passed", (await Assert.ThrowsAsync<BusinessRuleException>(block)).Code);
        Assert.Equal(accepted ? "Works" : null, _unit.BlockReason);
    }

    [Fact]
    public async Task ChangeCommercialStatusCommandHandler_changes_the_commercial_status()
    {
        _unit.ChangeAvailability(AvailabilityStatus.Open);
        Answer.IsDone(await new ChangeCommercialStatusCommandHandler(_changer).Handle(new ChangeCommercialStatusCommand(Id, CommercialStatus.Reserved, 7), Ct));
        Assert.Equal(CommercialStatus.Reserved, _unit.CommercialStatus);
    }

    [Fact]
    public async Task PublishUnitCommandHandler_publishes_only_a_marketable_unit()
    {
        var handler = new PublishUnitCommandHandler(_changer);
        await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(new PublishUnitCommand(Id, 7), Ct));
        MakeMarketable();
        Answer.IsDone(await handler.Handle(new PublishUnitCommand(Id, 7), Ct));
        Assert.Equal(PublicationStatus.Published, _unit.PublicationStatus);
    }

    [Fact]
    public async Task UnpublishUnitCommandHandler_withdraws_the_unit()
    {
        MakeMarketable();
        _unit.Publish();
        Answer.IsDone(await new UnpublishUnitCommandHandler(_changer).Handle(new UnpublishUnitCommand(Id, 7), Ct));
        Assert.Equal(PublicationStatus.Hidden, _unit.PublicationStatus);
    }

    private void MakeMarketable()
    {
        _unit.ChangePhysicalStatus(PhysicalStatus.Ready);
        _unit.ChangeAvailability(AvailabilityStatus.Open);
        _unit.AddMedia(UnitMediaKind.Image, "k", "a.png", "image/png", 1);
    }
}
