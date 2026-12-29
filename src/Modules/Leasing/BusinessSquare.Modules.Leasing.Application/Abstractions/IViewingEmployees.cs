using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

public interface IViewingEmployees
{
    /// <summary>The employees who may show the unit of this request.</summary>
    Task<IReadOnlyList<LeadEmployeeDto>> ListAsync(Guid leadId, CancellationToken ct);
}
