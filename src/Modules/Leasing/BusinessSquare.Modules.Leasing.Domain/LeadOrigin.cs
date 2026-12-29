namespace BusinessSquare.Modules.Leasing.Domain;

/// <summary>How the visitor reached the form.</summary>
/// <param name="Language">"ar" or "en".</param>
public sealed record LeadOrigin(string Language, string? Page, string? UtmSource, string? UtmMedium, string? UtmCampaign);
