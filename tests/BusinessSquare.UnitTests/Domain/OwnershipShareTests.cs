using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Ownership.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Domain;

/// <summary>Compares the rule with simply adding up every single day, over thousands of random histories.</summary>
public class OwnershipShareTests
{
    private const int Days = 30;

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void A_share_is_accepted_exactly_when_no_day_exceeds_100_percent(int seed)
    {
        var random = new Random(seed);
        var (accepted, refused) = (0, 0);
        for (var history = 0; history < 500; history++)
        {
            var (property, operatorId) = (Guid.NewGuid(), Guid.NewGuid());
            var held = new List<PropertyOwnership>();
            for (var i = 0; i < 12; i++)
            {
                var first = random.Next(Days);
                var from = Samples.Day.AddDays(first);
                DateOnly? to = random.Next(4) == 0 ? null : Samples.Day.AddDays(random.Next(first, Days));
                var share = random.Next(1, 1_000_001) / 10_000m;
                var fits = Period(from, to).All(day => held.Where(x => x.Covers(day)).Sum(x => x.SharePercentage) + share <= 100);
                try
                {
                    held.Add(PropertyOwnership.Assign(property, operatorId, Guid.NewGuid(), share, from, to, held));
                    Assert.True(fits, $"{share}% from {from} to {to} was accepted");
                    accepted++;
                }
                catch (BusinessRuleException refusal)
                {
                    Assert.False(fits, $"{share}% from {from} to {to} was refused");
                    // The message tells how much is left, so exactly that much has to fit.
                    var left = (decimal)refusal.Args[0];
                    if (left > 0) held.Add(PropertyOwnership.Assign(property, operatorId, Guid.NewGuid(), left, from, to, held));
                    refused++;
                }
            }
        }
        Assert.True(accepted > 500 && refused > 500, $"{accepted} accepted, {refused} refused");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("100.0001")]
    public void A_share_outside_0_to_100_is_refused(string share) => Assert.Equal("ownership.invalid_share",
        Assert.Throws<BusinessRuleException>(() => PropertyOwnership.Assign(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), decimal.Parse(share, System.Globalization.CultureInfo.InvariantCulture), Samples.Day, null, [])).Code);

    // Open-ended shares are compared over the same window; nothing starts after it.
    private static IEnumerable<DateOnly> Period(DateOnly from, DateOnly? to) =>
        Enumerable.Range(0, Days + 1).Select(x => Samples.Day.AddDays(x)).Where(x => x >= from && (to is null || x <= to));
}
