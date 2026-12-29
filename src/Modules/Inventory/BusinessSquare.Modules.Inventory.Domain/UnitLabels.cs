namespace BusinessSquare.Modules.Inventory.Domain;

public static class UnitLabels
{
    /// <summary>"Available" only while the unit is really free. A signed contract keeps the unit reserved until the handover.</summary>
    public static UnitLabel For(PhysicalStatus physical, AvailabilityStatus availability, CommercialStatus commercial) => (physical, availability, commercial) switch
    {
        (_, _, CommercialStatus.Occupied) => UnitLabel.Occupied,
        (_, _, CommercialStatus.Reserved or CommercialStatus.Signed) => UnitLabel.Reserved,
        (_, AvailabilityStatus.OffMarket, _) => UnitLabel.OffMarket,
        (_, AvailabilityStatus.Blocked, _) => UnitLabel.Blocked,
        (PhysicalStatus.Ready, _, _) => UnitLabel.Available,
        _ => UnitLabel.NotReady
    };
}
