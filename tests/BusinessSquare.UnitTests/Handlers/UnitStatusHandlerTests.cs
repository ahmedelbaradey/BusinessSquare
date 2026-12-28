using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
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
        Answer.IsDone(await new ChangePhysicalStatusCommandHandler(_changer).Handle(new ChangePhysicalStatusCommand(Id, PhysicalStatus.UnderFitOut, 7), Ct));
        Assert.Equal(PhysicalStatus.UnderFitOut, _unit.PhysicalStatus);
    }

    [Fact]
    public async Task ChangeAvailabilityCommandHandler_changes_the_availability()
    {
        MakeReady();
        Answer.IsDone(await new ChangeAvailabilityCommandHandler(_changer).Handle(new ChangeAvailabilityCommand(Id, AvailabilityStatus.Available, 7), Ct));
        Assert.Equal(AvailabilityStatus.Available, _unit.AvailabilityStatus);
    }

    [Fact]
    public async Task ChangeCommercialStatusCommandHandler_changes_the_commercial_status()
    {
        Answer.IsDone(await new ChangeCommercialStatusCommandHandler(_changer).Handle(new ChangeCommercialStatusCommand(Id, CommercialStatus.Offered, 7), Ct));
        Assert.Equal(CommercialStatus.Offered, _unit.CommercialStatus);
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
        Assert.Equal(PublicationStatus.Unpublished, _unit.PublicationStatus);
    }

    private void MakeReady()
    {
        _unit.ChangePhysicalStatus(PhysicalStatus.UnderFitOut);
        _unit.ChangePhysicalStatus(PhysicalStatus.Ready);
    }

    private void MakeMarketable()
    {
        MakeReady();
        _unit.ChangeAvailability(AvailabilityStatus.Available);
        _unit.ChangeCommercialStatus(CommercialStatus.Offered);
    }
}
