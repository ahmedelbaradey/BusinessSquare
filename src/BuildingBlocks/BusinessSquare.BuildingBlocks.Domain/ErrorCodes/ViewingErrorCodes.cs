namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: viewing. Each code is also the key of its message in SharedResources.</summary>
public static class ViewingErrorCodes
{
    public const string NotFound = "viewing.not_found";
    public const string NotInTheFuture = "viewing.not_in_the_future";
    public const string AlreadyPlanned = "viewing.already_planned";
    public const string UnitNeeded = "viewing.unit_needed";
    public const string EmployeeCannotShowIt = "viewing.employee_cannot_show_it";
    public const string Closed = "viewing.closed";
    public const string NotStarted = "viewing.not_started";
}
