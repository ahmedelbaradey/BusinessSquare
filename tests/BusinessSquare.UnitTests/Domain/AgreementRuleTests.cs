using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Ownership.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Domain;

public class AgreementRuleTests
{
    private static readonly Guid Property = Guid.NewGuid(), Owner = Guid.NewGuid();
    private static readonly PropertyOwnership Held = PropertyOwnership.Assign(Property, Guid.NewGuid(), Owner, 50, Samples.Day, Samples.Day.AddDays(10), []);
    private static readonly AgreementTerms Whole = new(Owner, AgreementType.Lease, AgreementCoverage.Property, Property, "R", Samples.Day, null);

    [Theory]
    [InlineData(AgreementType.Management)]
    [InlineData(AgreementType.Lease)]
    [InlineData(AgreementType.RevenueSharing)]
    [InlineData(AgreementType.Fill)]
    public void Any_type_fits_any_property(AgreementType type)
    {
        var agreement = Draft(Whole with { Type = type });
        Assert.Equal((type, AgreementStatus.Draft, Property), (agreement.Type, agreement.Status, agreement.PlaceId));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(10, true)]
    [InlineData(-1, false)]
    [InlineData(11, false)]
    public void Whoever_signs_for_the_whole_property_owns_a_share_on_the_first_day(int day, bool accepted)
    {
        var error = Record.Exception(() => Draft(Whole with { StartDate = Samples.Day.AddDays(day) }));
        Assert.Equal(accepted ? null : "agreement.party_is_not_owner", (error as BusinessRuleException)?.Code);
    }

    /// <summary>Shares are recorded for whole properties. The owner of one office in a tower has none.</summary>
    [Theory]
    [InlineData(AgreementCoverage.Building)]
    [InlineData(AgreementCoverage.Floor)]
    [InlineData(AgreementCoverage.Unit)]
    public void Whoever_signs_for_a_part_needs_no_share_of_the_property(AgreementCoverage coverage)
    {
        var place = Guid.NewGuid();
        var agreement = Draft(Whole with { OwnerId = Guid.NewGuid(), Coverage = coverage, PlaceId = place });
        Assert.Equal((Property, coverage, place), (agreement.PropertyId, agreement.Coverage, agreement.PlaceId));
    }

    [Fact]
    public void It_cannot_end_before_it_starts() => Assert.Equal("agreement.invalid_period",
        Assert.Throws<BusinessRuleException>(() => Draft(Whole with { EndDate = Samples.Day.AddDays(-1) })).Code);

    private static OwnershipAgreement Draft(AgreementTerms terms) => OwnershipAgreement.Draft(Property, Guid.NewGuid(), terms, [Held]);
}
