using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Ownership.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Domain;

/// <summary>Every status against every other one. The allowed moves are written out here, so changing one has to be deliberate.</summary>
public class StatusTransitionTests
{
    public static TheoryData<PhysicalStatus, PhysicalStatus, bool> Physical => All<PhysicalStatus>(
        "CoreAndShell>UnderFitOut UnderFitOut>Ready UnderFitOut>CoreAndShell Ready>UnderMaintenance Ready>UnderFitOut UnderMaintenance>Ready UnderMaintenance>UnderFitOut");

    public static TheoryData<AvailabilityStatus, AvailabilityStatus, bool> Availability => All<AvailabilityStatus>(
        "Unavailable>Available Available>Reserved Available>Unavailable Reserved>Available Reserved>Occupied Occupied>Unavailable");

    public static TheoryData<CommercialStatus, CommercialStatus, bool> Commercial => All<CommercialStatus>(
        "NotOffered>Offered Offered>UnderNegotiation Offered>NotOffered UnderNegotiation>Leased UnderNegotiation>Offered Leased>Offered Leased>NotOffered");

    public static TheoryData<AgreementStatus, AgreementStatus, bool> Agreement => All<AgreementStatus>("Draft>Active Draft>Terminated Active>Terminated");

    [Theory, MemberData(nameof(Physical))]
    public void Physical_status(PhysicalStatus from, PhysicalStatus to, bool allowed) =>
        Check(allowed, "unit.invalid_physical_transition", () => UnitTransitions.Physical.EnsureCanMove(from, to));

    [Theory, MemberData(nameof(Availability))]
    public void Availability_status(AvailabilityStatus from, AvailabilityStatus to, bool allowed) =>
        Check(allowed, "unit.invalid_availability_transition", () => UnitTransitions.Availability.EnsureCanMove(from, to));

    [Theory, MemberData(nameof(Commercial))]
    public void Commercial_status(CommercialStatus from, CommercialStatus to, bool allowed) =>
        Check(allowed, "unit.invalid_commercial_transition", () => UnitTransitions.Commercial.EnsureCanMove(from, to));

    [Theory, MemberData(nameof(Agreement))]
    public void Agreement_status(AgreementStatus from, AgreementStatus to, bool allowed)
    {
        var (property, owner) = (Guid.NewGuid(), Guid.NewGuid());
        var held = PropertyOwnership.Assign(property, Guid.NewGuid(), owner, 100, Samples.Day, null, []);
        var agreement = OwnershipAgreement.Draft(property, Guid.NewGuid(), owner, AgreementType.MasterLease, "R", Samples.Day, null, "MasterLease", [held]);
        if (from != AgreementStatus.Draft) agreement.MoveTo(from);
        Check(allowed, "agreement.invalid_transition", () => agreement.MoveTo(to));
    }

    private static void Check(bool allowed, string code, Action move)
    {
        if (allowed) move();
        else Assert.Equal(code, Assert.Throws<BusinessRuleException>(move).Code);
    }

    private static TheoryData<T, T, bool> All<T>(string allowed) where T : struct, Enum
    {
        var moves = allowed.Split(' ');
        var data = new TheoryData<T, T, bool>();
        foreach (var from in Enum.GetValues<T>())
        foreach (var to in Enum.GetValues<T>())
            data.Add(from, to, moves.Contains($"{from}>{to}"));
        Assert.Equal(moves.Length, data.Count(x => (bool)x[2]));
        return data;
    }
}
