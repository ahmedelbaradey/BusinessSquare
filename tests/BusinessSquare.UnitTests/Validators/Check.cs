using FluentValidation;
using Xunit;

namespace BusinessSquare.UnitTests.Validators;

/// <summary>Says which fields a validator refuses.</summary>
internal static class Check
{
    public static void Accepts<T>(IValidator<T> validator, T input) => Refuses(validator, input);

    public static void Refuses<T>(IValidator<T> validator, T input, params string[] fields) =>
        Assert.Equal(fields.Order(), validator.Validate(input).Errors.Select(x => x.PropertyName).Distinct().Order());
}
