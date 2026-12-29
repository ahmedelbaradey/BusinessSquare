namespace BusinessSquare.Shared.Contracts;

/// <summary>How much of the area we let ourselves is occupied.</summary>
/// <param name="Rate">Occupied area as a percentage of the lettable area, 0 to 100. Null when there is nothing to let.</param>
public sealed record OccupancyFigures(decimal? Rate, decimal OccupiedAreaSqm, decimal LettableAreaSqm, int OccupiedUnits, int LettableUnits);
