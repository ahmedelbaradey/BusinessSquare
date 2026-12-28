namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: ownership. Each code is also the key of its message in SharedResources.</summary>
public static class OwnershipErrorCodes
{
    public const string NotFound = "ownership.not_found";
    public const string InvalidShare = "ownership.invalid_share";
    public const string InvalidPeriod = "ownership.invalid_period";
    public const string OwnerAlreadyAssigned = "ownership.owner_already_assigned";
    public const string Exceeds100 = "ownership.exceeds_100";
}
