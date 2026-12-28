using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Properties.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Domain;

public class AgreementRuleTests
{
    private static readonly Guid Property = Guid.NewGuid(), Owner = Guid.NewGuid();
    private static readonly PropertyOwnership Held = PropertyOwnership.Assign(Property, Guid.NewGuid(), Owner, 50, Samples.Day, Samples.Day.AddDays(10), []);

    public static TheoryData<AgreementType, OperatingModel> Pairs()
    {
        var pairs = new TheoryData<AgreementType, OperatingModel>();
        foreach (var type in Enum.GetValues<AgreementType>())
        foreach (var model in Enum.GetValues<OperatingModel>())
            pairs.Add(type, model);
        return pairs;
    }

    /// <summary>A property the company owns itself needs no agreement, so no type fits it.</summary>
    [Theory, MemberData(nameof(Pairs))]
    public void The_type_must_match_how_the_property_is_operated(AgreementType type, OperatingModel model)
    {
        if (type.ToString() == model.ToString()) Assert.Equal(AgreementStatus.Draft, Draft(type, model).Status);
        else Assert.Equal("agreement.type_does_not_match_property", Assert.Throws<BusinessRuleException>(() => Draft(type, model)).Code);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(10, true)]
    [InlineData(-1, false)]
    [InlineData(11, false)]
    public void The_party_must_own_a_share_on_the_first_day(int day, bool accepted)
    {
        var error = Record.Exception(() => Draft(AgreementType.MasterLease, OperatingModel.MasterLease, day));
        Assert.Equal(accepted ? null : "agreement.party_is_not_owner", (error as BusinessRuleException)?.Code);
    }

    [Fact]
    public void It_cannot_end_before_it_starts() => Assert.Equal("agreement.invalid_period", Assert.Throws<BusinessRuleException>(() =>
        OwnershipAgreement.Draft(Property, Guid.NewGuid(), Owner, AgreementType.MasterLease, "R", Samples.Day, Samples.Day.AddDays(-1), "MasterLease", [Held])).Code);

    private static OwnershipAgreement Draft(AgreementType type, OperatingModel model, int day = 0) =>
        OwnershipAgreement.Draft(Property, Guid.NewGuid(), Owner, type, "R", Samples.Day.AddDays(day), null, model.ToString(), [Held]);
}
