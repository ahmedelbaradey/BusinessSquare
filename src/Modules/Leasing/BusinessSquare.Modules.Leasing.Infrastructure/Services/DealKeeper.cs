using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>
/// Decided by the project owner on 29 December 2026 for rule R07: another request by the same person joins their open deal when
/// it is about the same unit, and opens a new deal when it is about another one.
/// </summary>
internal sealed class DealKeeper(ICrmDeals deals, IPropertyDirectory properties, IOrganizationDirectory organizations)
{
    public async Task<string> AddRequestAsync(string contactId, Lead lead, CancellationToken ct)
    {
        var dealId = await deals.FindOpenAsync(contactId, lead.UnitId, ct) ?? await deals.CreateAsync(contactId, await DescribeAsync(lead, ct), ct);
        await deals.RecordRequestAsync(dealId, new CrmRequest(lead.Reference, lead.CreatedAt,
            new Visitor(lead.Name, lead.Phone, lead.Email, lead.Company),
            new ViewingWishes(lead.ContactBy, lead.TeamSize, lead.MoveInDate, lead.Notes),
            new LeadOrigin(lead.Language, lead.Page, lead.UtmSource, lead.UtmMedium, lead.UtmCampaign)), ct);
        return dealId;
    }

    private async Task<CrmDeal> DescribeAsync(Lead lead, CancellationToken ct) => new(
        lead.UnitId, lead.UnitCode,
        (await properties.GetNamesAsync([lead.PropertyId], ct)).GetValueOrDefault(lead.PropertyId),
        (await organizations.GetNamesAsync([lead.OrganizationId], ct)).GetValueOrDefault(lead.OrganizationId),
        lead.Source, lead.UtmSource, lead.UtmMedium, lead.UtmCampaign);
}
