namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Problems with a single field. Each code is also the key of its message in SharedResources.</summary>
public static class ValidationErrorCodes
{
    public const string Required = "validation.required";
    public const string TooLong = "validation.too_long";
    public const string InvalidFormat = "validation.invalid_format";
    public const string InvalidEmail = "validation.invalid_email";
    public const string NotAnOption = "validation.not_an_option";
    public const string OutOfRange = "validation.out_of_range";
    public const string TooSmall = "validation.too_small";
    public const string BelowMinimum = "validation.below_minimum";
    public const string TooLarge = "validation.too_large";
    public const string AboveMaximum = "validation.above_maximum";
    public const string TooManyDecimals = "validation.too_many_decimals";
    public const string InvalidValue = "validation.invalid_value";
    public const string CodeFormat = "validation.code_format";
    public const string PasswordUnchanged = "validation.password_unchanged";
    public const string UnknownPermission = "validation.unknown_permission";
    public const string UnsupportedLanguage = "validation.unsupported_language";
    public const string SuspensionReasonRequired = "validation.suspension_reason_required";
    public const string FileSize = "validation.file_size";
    public const string EndsBeforeStart = "validation.ends_before_start";
    public const string BothCoordinates = "validation.both_coordinates";
    public const string PhoneNumber = "validation.phone_number";
    public const string PeriodTooLong = "validation.period_too_long";
    public const string OrganizationListedTwice = "validation.organization_listed_twice";
}
