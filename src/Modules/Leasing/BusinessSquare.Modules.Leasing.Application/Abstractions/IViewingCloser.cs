using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>Ends a viewing. With an employee given, only one that is theirs.</summary>
public interface IViewingCloser
{
    Task CancelAsync(Guid id, uint version, Guid? employeeId, CancellationToken ct);
    Task RecordOutcomeAsync(Guid id, ViewingOutcome outcome, uint version, Guid? employeeId, CancellationToken ct);
}
