using BusinessSquare.Modules.Leasing.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Domain;

/// <summary>Rules R04 and R07 of the kit.</summary>
public class PhoneNumberTests
{
    [Theory]
    [InlineData("01012345678", "+201012345678")]
    [InlineData("+201012345678", "+201012345678")]
    [InlineData("+20 (0)10 1234-5678", "+201012345678")]
    [InlineData("00201012345678", "+201012345678")]
    [InlineData(" 011 1234 5678 ", "+201112345678")]
    [InlineData("012-1234-5678", "+201212345678")]
    [InlineData("01512345678", "+201512345678")]
    [InlineData("٠١٠١٢٣٤٥٦٧٨", "+201012345678")]
    [InlineData("۰۱۰۱۲۳۴۵۶۷۸", "+201012345678")]
    [InlineData("\u202a+20 101 234 5678\u202c", "+201012345678")]
    [InlineData("+20223456789", "+20223456789")]
    [InlineData("+971 50 123 4567", "+971501234567")]
    [InlineData("0044 20 7946 0000", "+442079460000")]
    public void The_same_number_is_stored_the_same_way(string typed, string stored)
    {
        Assert.True(PhoneNumber.TryNormalize(typed, out var number));
        Assert.Equal(stored, number);
        Assert.InRange(number.Length, 1, PhoneNumber.MaxLength);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0101234567")]
    [InlineData("010123456789")]
    [InlineData("01312345678")]
    [InlineData("+201312345678")]
    [InlineData("+20101234567")]
    [InlineData("201012345678")]
    [InlineData("0223456789")]
    [InlineData("+0123456789")]
    [InlineData("+1234567")]
    [InlineData("+1234567890123456")]
    [InlineData("0101234567a")]
    [InlineData("010+12345678")]
    [InlineData("01012345678\0")]
    public void Anything_else_is_refused(string? typed)
    {
        Assert.False(PhoneNumber.TryNormalize(typed, out var number));
        Assert.Equal("", number);
    }
}
