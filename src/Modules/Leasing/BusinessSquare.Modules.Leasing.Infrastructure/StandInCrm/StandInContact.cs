namespace BusinessSquare.Modules.Leasing.Infrastructure.StandInCrm;

internal sealed class StandInContact
{
    public required string Id { get; init; }
    public required string Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Company { get; set; }
}
