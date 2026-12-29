using System.Security.Cryptography;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>
/// "BS-7K3M9QXT". Random, so it does not tell how many requests there are, and without letters and digits that are easily
/// mistaken for each other on the phone.
/// </summary>
internal static class LeadReference
{
    private const string Characters = "23456789ABCDEFGHJKMNPQRSTUVWXYZ";

    public static string New() => "BS-" + RandomNumberGenerator.GetString(Characters, 8);
}
