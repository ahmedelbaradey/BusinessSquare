using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Inventory.Domain;

public static class UnitTransitions
{
    public static readonly StateMachine<PhysicalStatus> Physical = new("unit.invalid_physical_transition", new Dictionary<PhysicalStatus, PhysicalStatus[]>
    {
        [PhysicalStatus.CoreAndShell] = [PhysicalStatus.UnderFitOut],
        [PhysicalStatus.UnderFitOut] = [PhysicalStatus.Ready, PhysicalStatus.CoreAndShell],
        [PhysicalStatus.Ready] = [PhysicalStatus.UnderMaintenance, PhysicalStatus.UnderFitOut],
        [PhysicalStatus.UnderMaintenance] = [PhysicalStatus.Ready, PhysicalStatus.UnderFitOut]
    });

    public static readonly StateMachine<AvailabilityStatus> Availability = new("unit.invalid_availability_transition", new Dictionary<AvailabilityStatus, AvailabilityStatus[]>
    {
        [AvailabilityStatus.Unavailable] = [AvailabilityStatus.Available],
        [AvailabilityStatus.Available] = [AvailabilityStatus.Reserved, AvailabilityStatus.Unavailable],
        [AvailabilityStatus.Reserved] = [AvailabilityStatus.Available, AvailabilityStatus.Occupied],
        [AvailabilityStatus.Occupied] = [AvailabilityStatus.Unavailable]
    });

    public static readonly StateMachine<CommercialStatus> Commercial = new("unit.invalid_commercial_transition", new Dictionary<CommercialStatus, CommercialStatus[]>
    {
        [CommercialStatus.NotOffered] = [CommercialStatus.Offered],
        [CommercialStatus.Offered] = [CommercialStatus.UnderNegotiation, CommercialStatus.NotOffered],
        [CommercialStatus.UnderNegotiation] = [CommercialStatus.Leased, CommercialStatus.Offered],
        [CommercialStatus.Leased] = [CommercialStatus.Offered, CommercialStatus.NotOffered]
    });
}
