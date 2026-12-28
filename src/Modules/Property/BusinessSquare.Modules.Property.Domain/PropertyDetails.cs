namespace BusinessSquare.Modules.Properties.Domain;

public sealed record PropertyDetails(
    string NameAr, string NameEn, string? DescriptionAr, string? DescriptionEn, string Governorate, string City,
    string AddressAr, string AddressEn, decimal? Latitude, decimal? Longitude);
