namespace BusinessSquare.Modules.Inventory.Infrastructure.Services;

/// <summary>The "Website" section of the settings.</summary>
internal sealed class WebsiteOptions
{
    public const string Section = "Website";

    /// <summary>From this area on a unit counts as a large space, which has a section of its own on the website (R54).</summary>
    public decimal LargeSpaceSqm { get; init; } = 500;
}
