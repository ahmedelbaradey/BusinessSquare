namespace BusinessSquare.Modules.Leasing.Api.Requests;

public sealed record RescheduleViewingRequest(DateTimeOffset StartsAt, Guid EmployeeId, uint Version);
