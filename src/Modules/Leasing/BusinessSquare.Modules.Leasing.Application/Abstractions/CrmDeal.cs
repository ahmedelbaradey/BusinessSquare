using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <param name="Branch">The organization that runs the property.</param>
public sealed record CrmDeal(
    Guid UnitId, string UnitCode, LocalizedName? Property, LocalizedName? Branch, LeadSource Source, string? UtmSource, string? UtmMedium, string? UtmCampaign);
