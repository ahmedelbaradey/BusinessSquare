namespace BusinessSquare.Modules.Organizations.Api.Requests;

public sealed record UpdateOrganizationRequest(
    string NameAr, string NameEn, string? CommercialRegistrationNumber, string? TaxNumber, bool IsActive, uint Version);
