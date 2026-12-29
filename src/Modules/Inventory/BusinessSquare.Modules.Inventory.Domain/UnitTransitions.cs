using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Modules.Inventory.Domain;

public static class UnitTransitions
{
    public static readonly StateMachine<PhysicalStatus> Physical = new(UnitErrorCodes.InvalidPhysicalTransition, new Dictionary<PhysicalStatus, PhysicalStatus[]>
    {
        [PhysicalStatus.AwaitingInspection] = [PhysicalStatus.Ready, PhysicalStatus.UnderMaintenance],
        [PhysicalStatus.Ready] = [PhysicalStatus.UnderMaintenance, PhysicalStatus.AwaitingInspection],
        [PhysicalStatus.UnderMaintenance] = [PhysicalStatus.Ready, PhysicalStatus.AwaitingInspection]
    });

    /// <summary>Blocked can also follow Blocked, to correct the reason or move the end date.</summary>
    public static readonly StateMachine<AvailabilityStatus> Availability = new(UnitErrorCodes.InvalidAvailabilityTransition, new Dictionary<AvailabilityStatus, AvailabilityStatus[]>
    {
        [AvailabilityStatus.Open] = [AvailabilityStatus.Blocked, AvailabilityStatus.OffMarket],
        [AvailabilityStatus.Blocked] = [AvailabilityStatus.Open, AvailabilityStatus.OffMarket, AvailabilityStatus.Blocked],
        [AvailabilityStatus.OffMarket] = [AvailabilityStatus.Open, AvailabilityStatus.Blocked]
    });

    public static readonly StateMachine<CommercialStatus> Commercial = new(UnitErrorCodes.InvalidCommercialTransition, new Dictionary<CommercialStatus, CommercialStatus[]>
    {
        [CommercialStatus.Vacant] = [CommercialStatus.Reserved],
        [CommercialStatus.Reserved] = [CommercialStatus.Signed, CommercialStatus.Vacant],
        [CommercialStatus.Signed] = [CommercialStatus.Occupied, CommercialStatus.Vacant],
        [CommercialStatus.Occupied] = [CommercialStatus.Vacant]
    });
}
