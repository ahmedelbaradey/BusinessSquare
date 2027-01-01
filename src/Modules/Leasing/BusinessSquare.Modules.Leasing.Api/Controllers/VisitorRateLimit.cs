namespace BusinessSquare.Modules.Leasing.Api.Controllers;

/// <summary>One limit for all forms on the website, counted per visitor's address.</summary>
public static class VisitorRateLimit
{
    public const string Policy = "visitor-requests";
}
