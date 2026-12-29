namespace BusinessSquare.Modules.Inventory.Domain;

/// <summary>Which units count towards occupancy: the ones we let ourselves, for longer than a day.</summary>
public static class LettableArea
{
    public static bool Includes(UnitType type, AvailabilityStatus availability, bool isFill) =>
        !isFill && availability != AvailabilityStatus.OffMarket && type is not (UnitType.MeetingRoom or UnitType.DayOffice);
}
