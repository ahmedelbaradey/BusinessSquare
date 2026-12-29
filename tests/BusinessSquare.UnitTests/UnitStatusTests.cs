using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Domain;
using Xunit;

namespace BusinessSquare.UnitTests;

public class UnitStatusTests
{
    private static readonly DateOnly Today = Samples.Day;

    private static Unit Lettable()
    {
        var unit = Samples.Unit();
        unit.AddMedia(UnitMediaKind.Image, "k", "a.png", "image/png", 1);
        unit.ChangePhysicalStatus(PhysicalStatus.Ready);
        unit.ChangeAvailability(AvailabilityStatus.Open);
        return unit;
    }

    private static Unit Published()
    {
        var unit = Lettable();
        unit.Publish();
        return unit;
    }

    private static Unit Occupied()
    {
        var unit = Lettable();
        foreach (var status in new[] { CommercialStatus.Reserved, CommercialStatus.Signed, CommercialStatus.Occupied }) unit.ChangeCommercialStatus(status);
        return unit;
    }

    private static void Fails(string code, Action action) => Assert.Equal(code, Assert.Throws<BusinessRuleException>(action).Code);

    [Fact]
    public void A_new_unit_waits_for_an_inspection_off_the_market()
    {
        var unit = Samples.Unit();
        Assert.Equal((PhysicalStatus.AwaitingInspection, AvailabilityStatus.OffMarket, CommercialStatus.Vacant, PublicationStatus.Hidden),
            (unit.PhysicalStatus, unit.AvailabilityStatus, unit.CommercialStatus, unit.PublicationStatus));
    }

    [Fact]
    public void A_unit_that_is_vacated_waits_for_an_inspection_before_it_is_published_again()
    {
        var unit = Occupied();
        unit.ChangeCommercialStatus(CommercialStatus.Vacant);
        Assert.Equal((PhysicalStatus.AwaitingInspection, CommercialStatus.Vacant), (unit.PhysicalStatus, unit.CommercialStatus));
        Fails("unit.not_marketable", unit.Publish);
        unit.ChangePhysicalStatus(PhysicalStatus.Ready);
        unit.Publish();
        Assert.Equal(PublicationStatus.Published, unit.PublicationStatus);
    }

    [Fact]
    public void A_reservation_that_falls_through_needs_no_inspection()
    {
        var unit = Lettable();
        unit.ChangeCommercialStatus(CommercialStatus.Reserved);
        unit.ChangeCommercialStatus(CommercialStatus.Vacant);
        Assert.Equal(PhysicalStatus.Ready, unit.PhysicalStatus);
    }

    [Fact]
    public void Steps_cannot_be_skipped()
    {
        Fails("unit.invalid_commercial_transition", () => Lettable().ChangeCommercialStatus(CommercialStatus.Signed));
        Fails("unit.invalid_commercial_transition", () => Lettable().ChangeCommercialStatus(CommercialStatus.Occupied));
        Fails("unit.invalid_availability_transition", () => Lettable().ChangeAvailability(AvailabilityStatus.Open));
        Fails("unit.invalid_physical_transition", () => Lettable().ChangePhysicalStatus(PhysicalStatus.Ready));
    }

    [Fact]
    public void Statuses_must_agree_with_each_other()
    {
        Fails("unit.must_be_open_first", () => Samples.Unit().ChangeCommercialStatus(CommercialStatus.Reserved));
        Fails("unit.must_be_vacant_first", () => Occupied().ChangeAvailability(AvailabilityStatus.OffMarket));
        Fails("unit.must_be_vacant_first", () => Occupied().Block("Works", Today, Today));
        Fails("unit.in_use", Occupied().EnsureCanBeDeleted);

        var damaged = Lettable();
        damaged.ChangeCommercialStatus(CommercialStatus.Reserved);
        damaged.ChangeCommercialStatus(CommercialStatus.Signed);
        damaged.ChangePhysicalStatus(PhysicalStatus.UnderMaintenance);
        Fails("unit.must_be_ready_first", () => damaged.ChangeCommercialStatus(CommercialStatus.Occupied));
    }

    [Fact]
    public void Blocking_needs_a_reason_and_an_end_date_that_has_not_passed()
    {
        var unit = Lettable();
        Fails("unit.block_needs_reason", () => unit.ChangeAvailability(AvailabilityStatus.Blocked));
        Fails("unit.block_end_passed", () => unit.Block("Works", Today.AddDays(-1), Today));

        unit.Block("Works", Today, Today);
        unit.Block("More works", Today.AddDays(9), Today);
        Assert.Equal((AvailabilityStatus.Blocked, "More works", Today.AddDays(9)), (unit.AvailabilityStatus, unit.BlockReason, unit.BlockedUntil));

        unit.ChangeAvailability(AvailabilityStatus.Open);
        Assert.Equal((AvailabilityStatus.Open, null, null), (unit.AvailabilityStatus, unit.BlockReason, unit.BlockedUntil));
    }

    [Fact]
    public void A_floor_plan_is_not_enough_to_publish()
    {
        var unit = Samples.Unit();
        unit.ChangePhysicalStatus(PhysicalStatus.Ready);
        unit.ChangeAvailability(AvailabilityStatus.Open);
        unit.AddMedia(UnitMediaKind.FloorPlan, "k", "a.pdf", "application/pdf", 1);
        Fails("unit.photo_required", unit.Publish);
    }

    public static TheoryData<string, Action<Unit>> ReasonsToHide => new()
    {
        { "maintenance", x => x.ChangePhysicalStatus(PhysicalStatus.UnderMaintenance) },
        { "inspection", x => x.ChangePhysicalStatus(PhysicalStatus.AwaitingInspection) },
        { "blocked", x => x.Block("Works", Today, Today) },
        { "off the market", x => x.ChangeAvailability(AvailabilityStatus.OffMarket) },
        { "reserved", x => x.ChangeCommercialStatus(CommercialStatus.Reserved) },
        { "last image deleted", x => x.ReleaseMedia(x.Media.Single().Id) }
    };

    [Theory, MemberData(nameof(ReasonsToHide))]
    public void A_published_unit_leaves_the_website_when_it_can_no_longer_be_let(string reason, Action<Unit> change)
    {
        var unit = Published();
        change(unit);
        Assert.True(unit.PublicationStatus == PublicationStatus.Hidden, reason);
    }

    [Fact]
    public void Deleting_another_file_leaves_a_unit_published()
    {
        var unit = Published();
        var plan = unit.AddMedia(UnitMediaKind.FloorPlan, "p", "a.pdf", "application/pdf", 1);
        var second = unit.AddMedia(UnitMediaKind.Image, "s", "b.png", "image/png", 1);
        Assert.Equal((plan, second), (unit.ReleaseMedia(plan.Id), unit.ReleaseMedia(second.Id)));
        Assert.Equal(PublicationStatus.Published, unit.PublicationStatus);
        Assert.Equal("unit.file_not_found", Assert.Throws<NotFoundException>(() => unit.ReleaseMedia(Guid.NewGuid())).Code);
    }

    [Theory]
    [InlineData(PhysicalStatus.Ready, AvailabilityStatus.Open, CommercialStatus.Vacant, UnitLabel.Available)]
    [InlineData(PhysicalStatus.UnderMaintenance, AvailabilityStatus.Open, CommercialStatus.Vacant, UnitLabel.NotReady)]
    [InlineData(PhysicalStatus.AwaitingInspection, AvailabilityStatus.Open, CommercialStatus.Vacant, UnitLabel.NotReady)]
    [InlineData(PhysicalStatus.AwaitingInspection, AvailabilityStatus.OffMarket, CommercialStatus.Vacant, UnitLabel.OffMarket)]
    [InlineData(PhysicalStatus.Ready, AvailabilityStatus.Blocked, CommercialStatus.Vacant, UnitLabel.Blocked)]
    [InlineData(PhysicalStatus.Ready, AvailabilityStatus.Open, CommercialStatus.Reserved, UnitLabel.Reserved)]
    [InlineData(PhysicalStatus.Ready, AvailabilityStatus.Open, CommercialStatus.Signed, UnitLabel.Reserved)]
    [InlineData(PhysicalStatus.UnderMaintenance, AvailabilityStatus.Open, CommercialStatus.Occupied, UnitLabel.Occupied)]
    public void People_see_one_label(PhysicalStatus physical, AvailabilityStatus availability, CommercialStatus commercial, UnitLabel label) =>
        Assert.Equal(label, UnitLabels.For(physical, availability, commercial));

    /// <summary>Walks every reachable combination, so a new transition cannot open a path to a contradiction.</summary>
    [Fact]
    public void No_sequence_of_changes_reaches_a_contradiction()
    {
        var steps = Enum.GetValues<PhysicalStatus>().Select(s => (Action<Unit>)(u => u.ChangePhysicalStatus(s)))
            .Concat(Enum.GetValues<AvailabilityStatus>().Select(s => (Action<Unit>)(u => u.ChangeAvailability(s))))
            .Concat(Enum.GetValues<CommercialStatus>().Select(s => (Action<Unit>)(u => u.ChangeCommercialStatus(s))))
            .Append(u => u.Block("Works", Today, Today)).Append(u => u.Publish()).Append(u => u.Unpublish()).ToArray();

        static Unit NewUnit()
        {
            var unit = Samples.Unit();
            unit.AddMedia(UnitMediaKind.Image, "k", "a.png", "image/png", 1);
            return unit;
        }

        static (PhysicalStatus P, AvailabilityStatus A, CommercialStatus C, PublicationStatus Pub) State(Unit u) =>
            (u.PhysicalStatus, u.AvailabilityStatus, u.CommercialStatus, u.PublicationStatus);

        var seen = new HashSet<(PhysicalStatus P, AvailabilityStatus A, CommercialStatus C, PublicationStatus Pub)> { State(NewUnit()) };
        var queue = new Queue<int[]>([[]]);
        while (queue.TryDequeue(out var path))
        {
            for (var i = 0; i < steps.Length; i++)
            {
                var unit = NewUnit();
                foreach (var step in path) steps[step](unit);
                try { steps[i](unit); }
                catch (BusinessRuleException) { continue; }

                var s = State(unit);
                Assert.True(s.C == CommercialStatus.Vacant || s.A == AvailabilityStatus.Open, $"taken but not open: {s}");
                Assert.True((s.A == AvailabilityStatus.Blocked) == (unit.BlockReason is not null && unit.BlockedUntil is not null), $"blocked without an explanation: {s}");
                Assert.True(s.Pub == PublicationStatus.Hidden || (s.P, s.A, s.C) == (PhysicalStatus.Ready, AvailabilityStatus.Open, CommercialStatus.Vacant), $"published but not lettable: {s}");
                if (seen.Add(s)) queue.Enqueue([.. path, i]);
            }
        }
        foreach (var a in Enum.GetValues<AvailabilityStatus>()) Assert.Contains(seen, x => x.A == a);
        foreach (var c in Enum.GetValues<CommercialStatus>()) Assert.Contains(seen, x => x.C == c);
    }
}
