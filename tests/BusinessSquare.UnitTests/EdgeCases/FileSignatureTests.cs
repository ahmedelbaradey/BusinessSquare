using BusinessSquare.Modules.Inventory.Application.Features.Media.Common;
using Xunit;

namespace BusinessSquare.UnitTests.EdgeCases;

public class FileSignatureTests
{
    [Theory]
    [InlineData("FFD8FFE000104A46494600", "image/jpeg")]
    [InlineData("89504E470D0A1A0A0000000D", "image/png")]
    [InlineData("524946462400000057454250", "image/webp")]
    [InlineData("255044462D312E37", "application/pdf")]
    [InlineData("", null)]
    [InlineData("FF", null)]
    [InlineData("FFD8", null)]
    [InlineData("89504E470D0A1A", null)]
    [InlineData("89504E470A0A1A0A", null)]
    [InlineData("5249464624000000574542", null)]
    [InlineData("524946462400000057415645", null)]
    [InlineData("25504446", null)]
    [InlineData("20255044462D", null)]
    [InlineData("4D5A90000300000004000000", null)]
    public async Task The_type_comes_from_the_first_bytes(string hex, string? type)
    {
        using var content = new MemoryStream(Convert.FromHexString(hex));
        content.Position = content.Length;
        Assert.Equal(type, await FileSignature.DetectAsync(content, CancellationToken.None));
        Assert.Equal(0, content.Position); // ready to be stored from the beginning
    }
}
