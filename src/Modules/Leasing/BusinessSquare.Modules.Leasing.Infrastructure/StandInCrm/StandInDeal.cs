namespace BusinessSquare.Modules.Leasing.Infrastructure.StandInCrm;

internal sealed class StandInDeal
{
    public required string Id { get; init; }
    public required string ContactId { get; init; }
    public required Guid UnitId { get; init; }
    public required string UnitCode { get; init; }
    public string? Property { get; init; }
    public string? Branch { get; init; }
    public required string Source { get; init; }
    public string? UtmSource { get; init; }
    public string? UtmMedium { get; init; }
    public string? UtmCampaign { get; init; }
    public required StandInDealStage Stage { get; init; }
    public string? EmployeeEmail { get; set; }
}
