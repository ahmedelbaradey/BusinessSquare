namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Common;

public interface ITenantFields
{
    string NameAr { get; }
    string NameEn { get; }
    string? CommercialRegistrationNumber { get; }
    string? TaxNumber { get; }
    string? ContactEmail { get; }
    string? ContactPhone { get; }
}
