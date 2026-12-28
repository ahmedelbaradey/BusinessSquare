using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.BuildingBlocks.Application.Validation;

/// <summary>The error code of each FluentValidation rule, used unless a validator names a more specific one with WithErrorCode.</summary>
public static class BuiltInRuleCodes
{
    private static readonly IReadOnlyDictionary<string, string> Codes = new Dictionary<string, string>
    {
        ["NotEmptyValidator"] = ValidationErrorCodes.Required,
        ["NotNullValidator"] = ValidationErrorCodes.Required,
        ["MaximumLengthValidator"] = ValidationErrorCodes.TooLong,
        ["RegularExpressionValidator"] = ValidationErrorCodes.InvalidFormat,
        ["EmailValidator"] = ValidationErrorCodes.InvalidEmail,
        ["EnumValidator"] = ValidationErrorCodes.NotAnOption,
        ["InclusiveBetweenValidator"] = ValidationErrorCodes.OutOfRange,
        ["GreaterThanValidator"] = ValidationErrorCodes.TooSmall,
        ["GreaterThanOrEqualValidator"] = ValidationErrorCodes.BelowMinimum,
        ["LessThanValidator"] = ValidationErrorCodes.TooLarge,
        ["LessThanOrEqualValidator"] = ValidationErrorCodes.AboveMaximum,
        ["ScalePrecisionValidator"] = ValidationErrorCodes.TooManyDecimals,
        ["PredicateValidator"] = ValidationErrorCodes.InvalidValue
    };

    public static bool Knows(string ruleName) => Codes.ContainsKey(ruleName);

    public static string CodeOf(string ruleName) => Codes.GetValueOrDefault(ruleName, ValidationErrorCodes.InvalidValue);
}
