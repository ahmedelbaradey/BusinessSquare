using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using FluentValidation;

namespace BusinessSquare.BuildingBlocks.Application.Validation;

/// <summary>What the code of an organization, property, building or unit may look like.</summary>
public static class RecordCodeRule
{
    // \z, not $, which would also accept a line break at the end.
    public static IRuleBuilderOptions<T, string> IsRecordCode<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule.NotEmpty().MaximumLength(30).Matches(@"^[A-Za-z0-9-]+\z").WithErrorCode(ValidationErrorCodes.CodeFormat);
}
