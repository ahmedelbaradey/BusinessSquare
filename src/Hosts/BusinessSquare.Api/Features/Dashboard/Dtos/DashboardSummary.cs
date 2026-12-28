namespace BusinessSquare.Api.Features.Dashboard.Dtos;

/// <param name="OccupancyRate">Occupied units as a percentage of all units, 0 to 100. Null when there are no units.</param>
public sealed record DashboardSummary(int TotalProperties, int TotalBuildings, int TotalUnits, int AvailableUnits, int OccupiedUnits, decimal? OccupancyRate);
