using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

public interface ILeadAssigner
{
    /// <summary>The employees who may take this request.</summary>
    Task<IReadOnlyList<LeadEmployeeDto>> ListEmployeesAsync(Guid leadId, CancellationToken ct);
    Task ProposeAsync(Guid leadId, Guid employeeId, uint version, CancellationToken ct);
}
