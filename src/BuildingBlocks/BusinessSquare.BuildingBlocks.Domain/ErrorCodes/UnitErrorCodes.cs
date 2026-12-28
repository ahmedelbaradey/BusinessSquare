namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: unit. Each code is also the key of its message in SharedResources.</summary>
public static class UnitErrorCodes
{
    public const string NotFound = "unit.not_found";
    public const string CannotChangeProperty = "unit.cannot_change_property";
    public const string InvalidPhysicalTransition = "unit.invalid_physical_transition";
    public const string InvalidAvailabilityTransition = "unit.invalid_availability_transition";
    public const string InvalidCommercialTransition = "unit.invalid_commercial_transition";
    public const string MustBeUnavailableFirst = "unit.must_be_unavailable_first";
    public const string MustBeReadyFirst = "unit.must_be_ready_first";
    public const string MustBeLeasedFirst = "unit.must_be_leased_first";
    public const string MustBeReservedFirst = "unit.must_be_reserved_first";
    public const string LeaseMustEndFirst = "unit.lease_must_end_first";
    public const string MustBeVacatedFirst = "unit.must_be_vacated_first";
    public const string NotMarketable = "unit.not_marketable";
    public const string NotPublished = "unit.not_published";
    public const string InUse = "unit.in_use";
    public const string TooManyFiles = "unit.too_many_files";
    public const string UnsupportedFile = "unit.unsupported_file";
    public const string FileNotFound = "unit.file_not_found";
}
