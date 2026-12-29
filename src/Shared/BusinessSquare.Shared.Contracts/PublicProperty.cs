namespace BusinessSquare.Shared.Contracts;

/// <summary>What the website says about a property.</summary>
public sealed record PublicProperty(
    Guid Id, LocalizedName Name, string Governorate, string City, LocalizedName Address, decimal? Latitude, decimal? Longitude);
