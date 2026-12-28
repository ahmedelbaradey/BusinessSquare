using BusinessSquare.Api.Validation;
using BusinessSquare.BuildingBlocks.Application.Validation;
using FluentValidation;

namespace BusinessSquare.Api.Setup;

/// <summary>Validators state rules only; their codes and messages come from the shared catalogue.</summary>
internal static class ValidationSetup
{
    public static IServiceCollection AddLocalizedValidation(this IServiceCollection services)
    {
        ValidatorOptions.Global.LanguageManager = new ResourceLanguageManager();
        ValidatorOptions.Global.ErrorCodeResolver = rule => BuiltInRuleCodes.CodeOf(rule.Name);
        return services;
    }
}
