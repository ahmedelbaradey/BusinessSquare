using System.Text;
using System.Text.RegularExpressions;

namespace BusinessSquare.Modules.Leasing.Domain;

/// <summary>
/// Rule R04: Egyptian mobiles have 11 digits and start with 010, 011, 012 or 015; other numbers start with + or 00.
/// Both are stored the same way, "+201012345678", so that the same person is recognized however they type it (R07).
/// </summary>
public static partial class PhoneNumber
{
    public const int MaxLength = 16;
    private const string Egypt = "+20";

    public static bool TryNormalize(string? typed, out string number)
    {
        number = "";
        var digits = Clean(typed);
        if (digits is null) return false;
        if (digits.StartsWith("00")) digits = "+" + digits[2..];
        if (LocalMobile().IsMatch(digits)) digits = Egypt + digits[1..];
        // People often keep the leading zero after the country code.
        if (digits.StartsWith(Egypt + "0")) digits = Egypt + digits[4..];
        var known = digits.StartsWith(Egypt + "1") ? EgyptianMobile().IsMatch(digits) : International().IsMatch(digits);
        if (known) number = digits;
        return known;
    }

    /// <summary>Drops spaces and punctuation and turns Arabic digits into Western ones. Null when something else is in it.</summary>
    private static string? Clean(string? typed)
    {
        var kept = new StringBuilder();
        foreach (var c in typed ?? "")
        {
            if (char.IsWhiteSpace(c) || Ignored.Contains(c)) continue;
            if (char.IsDigit(c)) kept.Append((char)('0' + (int)char.GetNumericValue(c)));
            else if (c == '+' && kept.Length == 0) kept.Append(c);
            else return null;
        }
        return kept.ToString();
    }

    // The last ones are invisible marks that come along when a number is copied from right-to-left text.
    private const string Ignored = "-.()/\u200e\u200f\u202a\u202b\u202c\u202d\u202e\u2066\u2067\u2068\u2069";

    [GeneratedRegex(@"^01[0125][0-9]{8}$")]
    private static partial Regex LocalMobile();

    [GeneratedRegex(@"^\+201[0125][0-9]{8}$")]
    private static partial Regex EgyptianMobile();

    [GeneratedRegex(@"^\+[1-9][0-9]{7,14}$")]
    private static partial Regex International();
}
