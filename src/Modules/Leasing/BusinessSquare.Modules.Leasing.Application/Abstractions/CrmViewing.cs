using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>How a viewing stands now.</summary>
public sealed record CrmViewing(Guid ViewingId, DateTimeOffset StartsAt, string? EmployeeEmail, ViewingStatus Status, ViewingOutcome? Outcome);
