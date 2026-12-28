using BusinessSquare.Modules.Tenancy.Domain;

namespace BusinessSquare.Modules.Tenancy.Api.Requests;

public sealed record UpdateTenantRequest(
    string NameAr, string NameEn, string? CommercialRegistrationNumber, string? TaxNumber, string? ContactEmail, string? ContactPhone,
    TenantStatus Status, uint Version);
