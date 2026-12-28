namespace BusinessSquare.Modules.Ownership.Domain;

public sealed record OwnerDetails(OwnerType Type, string NameAr, string NameEn, string? IdentificationNumber, string? Email, string? Phone);
