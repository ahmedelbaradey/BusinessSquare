namespace BusinessSquare.Modules.Leasing.Api.Requests;

public sealed record RescheduleMyViewingRequest(DateTimeOffset StartsAt, uint Version);
