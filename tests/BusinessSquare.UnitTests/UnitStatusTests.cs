using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Domain;
using Xunit;

namespace BusinessSquare.UnitTests;

public class UnitStatusTests
{
    private static readonly UnitLocation Location = new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
    private static readonly UnitDetails Details = new(UnitType.PrivateOffice, 50, 6, null, null, null, null);

    private static Unit NewUnit() => Unit.Create("A-1", Location, Details);

    private static Unit Marketable()
    {
        var unit = NewUnit();
        unit.ChangePhysicalStatus(PhysicalStatus.UnderFitOut);
        unit.ChangePhysicalStatus(PhysicalStatus.Ready);
        unit.ChangeAvailability(AvailabilityStatus.Available);
        unit.ChangeCommercialStatus(CommercialStatus.Offered);
        return unit;
    }

    private static void Fails(string code, Action action) => Assert.Equal(code, Assert.Throws<BusinessRuleException>(action).Code);

    [Fact]
    public void A_new_unit_is_not_usable_offered_or_public()
    {
        var unit = NewUnit();
        Assert.Equal((PhysicalStatus.CoreAndShell, AvailabilityStatus.Unavailable, CommercialStatus.NotOffered, PublicationStatus.Draft),
            (unit.PhysicalStatus, unit.AvailabilityStatus, unit.CommercialStatus, unit.PublicationStatus));
    }

    [Fact]
    public void Full_lease_cycle_is_possible()
    {
        var unit = Marketable();
        unit.Publish();
        unit.ChangeCommercialStatus(CommercialStatus.UnderNegotiation);
        unit.ChangeAvailability(AvailabilityStatus.Reserved);
        unit.ChangeCommercialStatus(CommercialStatus.Leased);
        unit.ChangeAvailability(AvailabilityStatus.Occupied);
        unit.ChangeAvailability(AvailabilityStatus.Unavailable);
        unit.ChangeCommercialStatus(CommercialStatus.Offered);
        unit.ChangeAvailability(AvailabilityStatus.Available);
        unit.Publish();
        Assert.Equal(PublicationStatus.Published, unit.PublicationStatus);
    }

    [Fact]
    public void Steps_cannot_be_skipped()
    {
        Fails("unit.invalid_physical_transition", () => NewUnit().ChangePhysicalStatus(PhysicalStatus.Ready));
        Fails("unit.invalid_availability_transition", () => NewUnit().ChangeAvailability(AvailabilityStatus.Occupied));
        Fails("unit.invalid_commercial_transition", () => NewUnit().ChangeCommercialStatus(CommercialStatus.Leased));
    }

    [Fact]
    public void Statuses_must_agree_with_each_other()
    {
        Fails("unit.must_be_ready_first", () => NewUnit().ChangeAvailability(AvailabilityStatus.Available));
        Fails("unit.must_be_unavailable_first", () => Marketable().ChangePhysicalStatus(PhysicalStatus.UnderMaintenance));
        Fails("unit.not_marketable", () => NewUnit().Publish());

        var reserved = Marketable();
        reserved.ChangeAvailability(AvailabilityStatus.Reserved);
        Fails("unit.must_be_leased_first", () => reserved.ChangeAvailability(AvailabilityStatus.Occupied));

        var negotiating = Marketable();
        negotiating.ChangeCommercialStatus(CommercialStatus.UnderNegotiation);
        Fails("unit.must_be_reserved_first", () => negotiating.ChangeCommercialStatus(CommercialStatus.Leased));
    }

    [Fact]
    public void A_published_unit_is_withdrawn_when_it_can_no_longer_be_rented()
    {
        var unit = Marketable();
        unit.Publish();
        unit.ChangeAvailability(AvailabilityStatus.Reserved);
        Assert.Equal(PublicationStatus.Unpublished, unit.PublicationStatus);
    }

    /// <summary>Walks every reachable combination, so a new transition cannot open a path to a contradiction.</summary>
    [Fact]
    public void No_sequence_of_changes_reaches_a_contradiction()
    {
        var steps = Enum.GetValues<PhysicalStatus>().Select(s => (Action<Unit>)(u => u.ChangePhysicalStatus(s)))
            .Concat(Enum.GetValues<AvailabilityStatus>().Select(s => (Action<Unit>)(u => u.ChangeAvailability(s))))
            .Concat(Enum.GetValues<CommercialStatus>().Select(s => (Action<Unit>)(u => u.ChangeCommercialStatus(s))))
            .Append(u => u.Publish()).Append(u => u.Unpublish()).ToArray();

        static (PhysicalStatus P, AvailabilityStatus A, CommercialStatus C, PublicationStatus Pub) State(Unit u) =>
            (u.PhysicalStatus, u.AvailabilityStatus, u.CommercialStatus, u.PublicationStatus);

        var seen = new HashSet<(PhysicalStatus, AvailabilityStatus, CommercialStatus, PublicationStatus)> { State(NewUnit()) };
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
                Assert.True(s.A == AvailabilityStatus.Unavailable || s.P == PhysicalStatus.Ready, $"usable but not ready: {s}");
                Assert.True(s.A != AvailabilityStatus.Occupied || s.C == CommercialStatus.Leased, $"occupied but not leased: {s}");
                Assert.True(s.A != AvailabilityStatus.Available || s.C != CommercialStatus.Leased, $"available but leased: {s}");
                Assert.True(s.Pub != PublicationStatus.Published || (s.A, s.C) == (AvailabilityStatus.Available, CommercialStatus.Offered), $"published but not rentable: {s}");
                if (seen.Add(s)) queue.Enqueue([.. path, i]);
            }
        }
        foreach (var a in Enum.GetValues<AvailabilityStatus>()) Assert.Contains(seen, x => x.Item2 == a);
        foreach (var c in Enum.GetValues<CommercialStatus>()) Assert.Contains(seen, x => x.Item3 == c);
    }
}
