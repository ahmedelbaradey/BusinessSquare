using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using Xunit;

namespace BusinessSquare.UnitTests.EdgeCases;

public class SearchPatternTests
{
    [Theory]
    [InlineData("tower", "%tower%")]
    [InlineData("  tower  ", "%tower%")]
    [InlineData("100%", @"%100\%%")]
    [InlineData("a_b", @"%a\_b%")]
    [InlineData(@"a\b", @"%a\\b%")]
    [InlineData(@"\%", @"%\\\%%")]
    [InlineData("برج", "%برج%")]
    public void Special_characters_are_taken_literally(string search, string pattern) => Assert.Equal(pattern, search.ToLikePattern());
}
