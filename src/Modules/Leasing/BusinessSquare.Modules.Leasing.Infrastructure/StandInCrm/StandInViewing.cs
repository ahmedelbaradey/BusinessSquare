using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Infrastructure.StandInCrm;

/// <summary>One viewing in the history of a deal.</summary>
internal sealed class StandInViewing
{
    public required Guid Id { get; init; }
    public required string DealId { get; init; }
    public required DateTimeOffset StartsAt { get; set; }
    public string? EmployeeEmail { get; set; }
    public required ViewingStatus Status { get; set; }
    public ViewingOutcome? Outcome { get; set; }
}
