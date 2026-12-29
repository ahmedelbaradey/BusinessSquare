using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>Fills in the names other modules keep: of the property and of the employees.</summary>
public interface ILeadNames
{
    Task<IReadOnlyList<LeadListItemDto>> AddToAsync(IReadOnlyList<LeadListItemDto> leads, CancellationToken ct);
    Task<LeadDto> AddToAsync(LeadDto lead, CancellationToken ct);
}
