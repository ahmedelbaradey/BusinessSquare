namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: agreement. Each code is also the key of its message in SharedResources.</summary>
public static class AgreementErrorCodes
{
    public const string NotFound = "agreement.not_found";
    public const string InvalidPeriod = "agreement.invalid_period";
    public const string PlaceNotFound = "agreement.place_not_found";
    public const string StillCovers = "agreement.still_covers";
    public const string PartyIsNotOwner = "agreement.party_is_not_owner";
    public const string InvalidTransition = "agreement.invalid_transition";
}
