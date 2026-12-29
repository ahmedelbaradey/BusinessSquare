using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Domain;
using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Common;

internal static class PhoneNumberRule
{
    public static IRuleBuilderOptions<T, string> IsPhoneNumber<T>(this IRuleBuilder<T, string> rule) =>
        rule.Must(x => string.IsNullOrWhiteSpace(x) || PhoneNumber.TryNormalize(x, out _)).WithErrorCode(ValidationErrorCodes.PhoneNumber);
}
