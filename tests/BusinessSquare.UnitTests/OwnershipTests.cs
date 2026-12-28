using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Ownership.Domain;
using Xunit;

namespace BusinessSquare.UnitTests;

public class OwnershipTests
{
    private static readonly Guid Property = Guid.NewGuid(), Operator = Guid.NewGuid();
    private static DateOnly D(int month, int day = 1) => new(2026, month, day);

    private static PropertyOwnership Assign(decimal share, DateOnly from, DateOnly? to, IReadOnlyCollection<PropertyOwnership> existing, Guid? owner = null) =>
        PropertyOwnership.Assign(Property, Operator, owner ?? Guid.NewGuid(), share, from, to, existing);

    private static void Fails(string code, Action action) => Assert.Equal(code, Assert.Throws<BusinessRuleException>(action).Code);

    [Fact]
    public void Several_owners_may_share_up_to_100_percent()
    {
        var a = Assign(60, D(1), null, []);
        var b = Assign(40, D(1), null, [a]);
        Fails("ownership.exceeds_100", () => Assign(0.0001m, D(3), null, [a, b]));
    }

    [Fact]
    public void Shares_only_add_up_while_their_periods_overlap()
    {
        var first = Assign(100, D(1), D(3, 31), []);
        var second = Assign(100, D(4), null, [first]);
        Fails("ownership.exceeds_100", () => Assign(10, D(3, 31), D(3, 31), [first, second]));
    }

    [Fact]
    public void Owners_who_never_overlap_each_other_are_not_summed()
    {
        var early = Assign(60, D(1), D(3, 31), []);
        var late = Assign(60, D(4), D(6, 30), [early]);
        Assert.Equal(40, Assign(40, D(1), D(6, 30), [early, late]).SharePercentage);
        Fails("ownership.exceeds_100", () => Assign(41, D(1), D(6, 30), [early, late]));
    }

    [Fact]
    public void An_owner_cannot_hold_two_shares_at_once()
    {
        var owner = Guid.NewGuid();
        var held = Assign(10, D(1), null, [], owner);
        Fails("ownership.owner_already_assigned", () => Assign(10, D(2), null, [held], owner));
    }

    [Fact]
    public void Ending_cannot_extend_or_invert_the_period()
    {
        var ownership = Assign(10, D(2), D(5), []);
        Fails("ownership.invalid_period", () => ownership.End(D(1)));
        Fails("ownership.invalid_period", () => ownership.End(D(6)));
        ownership.End(D(3));
        Assert.Equal(D(3), ownership.EffectiveTo);
    }

    [Fact]
    public void An_agreement_needs_a_real_owner_and_the_matching_type()
    {
        var owner = Guid.NewGuid();
        PropertyOwnership[] owners = [Assign(100, D(2), null, [], owner)];
        OwnershipAgreement Draft(Guid party, AgreementType type, DateOnly start) =>
            OwnershipAgreement.Draft(Property, Operator, party, type, "R-1", start, null, "MasterLease", owners);

        Fails("agreement.party_is_not_owner", () => Draft(Guid.NewGuid(), AgreementType.MasterLease, D(3)));
        Fails("agreement.party_is_not_owner", () => Draft(owner, AgreementType.MasterLease, D(1)));
        Fails("agreement.type_does_not_match_property", () => Draft(owner, AgreementType.RevenueShare, D(3)));

        var agreement = Draft(owner, AgreementType.MasterLease, D(3));
        agreement.MoveTo(AgreementStatus.Active);
        agreement.MoveTo(AgreementStatus.Terminated);
        Fails("agreement.invalid_transition", () => agreement.MoveTo(AgreementStatus.Active));
    }
}
