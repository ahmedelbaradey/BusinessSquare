namespace BusinessSquare.Modules.Leasing.Infrastructure.StandInCrm;

/// <summary>One request in the history of a deal.</summary>
internal sealed class StandInActivity
{
    public required string Reference { get; init; }
    public required string DealId { get; init; }
    public required DateTimeOffset SentAt { get; init; }

    /// <summary>What the visitor sent, as JSON.</summary>
    public required string Request { get; init; }
}
