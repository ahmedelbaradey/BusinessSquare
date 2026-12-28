using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;

/// <summary>The next values each status may move to. The server re-checks every change.</summary>
public sealed record UnitNextStatusesDto(
    IReadOnlyList<PhysicalStatus> Physical, IReadOnlyList<AvailabilityStatus> Availability, IReadOnlyList<CommercialStatus> Commercial);
