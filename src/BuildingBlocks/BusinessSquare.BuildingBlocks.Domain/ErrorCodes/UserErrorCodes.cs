namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: user. Each code is also the key of its message in SharedResources.</summary>
public static class UserErrorCodes
{
    public const string NotFound = "user.not_found";
    public const string DuplicateEmail = "user.duplicate_email";
    public const string Invalid = "user.invalid";
    public const string CannotChangeOwnStatus = "user.cannot_change_own_status";
    public const string LastSuperAdmin = "user.last_super_admin";
}
