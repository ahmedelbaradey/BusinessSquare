using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <param name="UnitId">Null when the person asks for no unit in particular.</param>
/// <param name="Branch">The organization that runs the property, or that takes the request when there is no unit.</param>
public sealed record CrmDeal(
    Guid? UnitId, string? UnitCode, LocalizedName? Property, LocalizedName? Branch, LeadSource Source, string? UtmSource, string? UtmMedium, string? UtmCampaign);
