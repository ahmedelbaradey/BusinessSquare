using System.Collections;
using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Shared.Resources;
using Xunit;

namespace BusinessSquare.UnitTests.Errors;

/// <summary>Every code has a message in both languages, and no message is left without its code.</summary>
public partial class ErrorCatalogueTests
{
    private static readonly List<string> Codes = typeof(CommonErrorCodes).Assembly.GetTypes().Where(x => x.Namespace == typeof(CommonErrorCodes).Namespace)
        .SelectMany(x => x.GetFields()).Select(x => (string)x.GetRawConstantValue()!).ToList();

    private static Dictionary<string, string> Messages(string language) => new ResourceManager(typeof(SharedResources))
        .GetResourceSet(new CultureInfo(language), createIfNotExists: true, tryParents: false)!
        .Cast<DictionaryEntry>().ToDictionary(x => (string)x.Key, x => (string)x.Value!);

    [Theory]
    [InlineData("")]
    [InlineData("ar")]
    public void Codes_and_messages_match_exactly(string language)
    {
        Assert.True(Codes.Count > 80);
        Assert.Equal(Codes.Count, Codes.Distinct().Count());
        var messages = Messages(language);
        Assert.Equal(Codes.Order(), messages.Keys.Order());
        Assert.DoesNotContain(messages, x => string.IsNullOrWhiteSpace(x.Value));
    }

    [Fact]
    public void Arabic_messages_are_arabic_and_keep_the_placeholders()
    {
        var english = Messages("");
        Assert.All(Messages("ar"), x =>
        {
            Assert.Matches(@"\p{IsArabic}", x.Value);
            Assert.Equal(Placeholder().Matches(english[x.Key]).Select(m => m.Value).Order(), Placeholder().Matches(x.Value).Select(m => m.Value).Order());
        });
    }

    [GeneratedRegex(@"\{[^}]+\}")]
    private static partial Regex Placeholder();
}
