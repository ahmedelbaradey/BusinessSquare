using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>With an employee given, only viewings are found that they show or whose request is theirs (R65).</summary>
public interface IViewingReader
{
    Task<IReadOnlyList<ViewingDto>> ListAsync(DateOnly from, DateOnly to, Guid? employeeId, CancellationToken ct);
    Task<IReadOnlyList<ViewingDto>> ListOfLeadAsync(Guid leadId, Guid? employeeId, CancellationToken ct);
    Task<ViewingDto> GetAsync(Guid id, Guid? employeeId, CancellationToken ct);
}
