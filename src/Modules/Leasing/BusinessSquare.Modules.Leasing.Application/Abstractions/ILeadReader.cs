using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

public interface ILeadReader
{
    Task<PaginatedResult<LeadListItemDto>> ListAsync(LeadFilter filter, IPagedQuery page, CancellationToken ct);

    /// <param name="employeeId">When given, only a request assigned to this employee is found.</param>
    Task<LeadDto> GetAsync(Guid id, Guid? employeeId, CancellationToken ct);
}
