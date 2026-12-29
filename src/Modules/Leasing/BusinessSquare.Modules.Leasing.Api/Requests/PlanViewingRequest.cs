namespace BusinessSquare.Modules.Leasing.Api.Requests;

/// <param name="StartsAt">With its offset from UTC, for example 2027-02-01T10:00:00+02:00.</param>
public sealed record PlanViewingRequest(DateTimeOffset StartsAt, Guid EmployeeId);
