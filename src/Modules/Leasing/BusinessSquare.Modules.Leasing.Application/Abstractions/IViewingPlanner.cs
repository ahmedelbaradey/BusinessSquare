namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>Sets and changes when a unit is shown and by whom.</summary>
public interface IViewingPlanner
{
    Task<Guid> PlanAsync(Guid leadId, DateTimeOffset startsAt, Guid employeeId, CancellationToken ct);

    /// <summary>The employee plans to show the unit themselves. The request has to be theirs.</summary>
    Task<Guid> PlanOwnAsync(Guid leadId, DateTimeOffset startsAt, Guid employeeId, CancellationToken ct);
    Task RescheduleAsync(Guid id, DateTimeOffset startsAt, Guid employeeId, uint version, CancellationToken ct);

    /// <summary>Changes only the time.</summary>
    Task RescheduleOwnAsync(Guid id, DateTimeOffset startsAt, Guid employeeId, uint version, CancellationToken ct);
}
