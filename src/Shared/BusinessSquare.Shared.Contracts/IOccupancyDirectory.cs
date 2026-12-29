namespace BusinessSquare.Shared.Contracts;

/// <summary>Implemented by Inventory. Results are limited to what the caller may access.</summary>
public interface IOccupancyDirectory
{
    Task<OccupancyFigures> MeasureAsync(CancellationToken ct);
}
