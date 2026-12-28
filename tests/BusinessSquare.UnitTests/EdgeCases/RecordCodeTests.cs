using BusinessSquare.BuildingBlocks.Application.Validation;
using FluentValidation;
using Xunit;

namespace BusinessSquare.UnitTests.EdgeCases;

public class RecordCodeTests
{
    [Theory]
    [InlineData("A", true)]
    [InlineData("a-1", true)]
    [InlineData("-", true)]
    [InlineData("123456789012345678901234567890", true)]
    [InlineData("1234567890123456789012345678901", false)]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData(null, false)]
    [InlineData("A-1\n", false)]
    [InlineData("\nA-1", false)]
    [InlineData("A 1", false)]
    [InlineData("A_1", false)]
    [InlineData("À1", false)]
    [InlineData("١٢٣", false)]
    [InlineData("وحدة", false)]
    public void A_code(string? code, bool accepted) => Assert.Equal(accepted, new Rule().Validate(new Record(code!)).IsValid);

    private sealed record Record(string Code);

    private sealed class Rule : AbstractValidator<Record>
    {
        public Rule() => RuleFor(x => x.Code).IsRecordCode();
    }
}
