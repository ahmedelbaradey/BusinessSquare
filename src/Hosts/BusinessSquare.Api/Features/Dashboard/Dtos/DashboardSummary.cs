using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Api.Features.Dashboard.Dtos;

public sealed record DashboardSummary(
    int TotalProperties, int TotalBuildings, int TotalUnits, int AvailableUnits, int OccupiedUnits, OccupancyFigures Occupancy);
