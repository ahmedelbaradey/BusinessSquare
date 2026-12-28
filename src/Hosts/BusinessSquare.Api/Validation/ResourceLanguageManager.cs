using System.Globalization;
using System.Resources;
using BusinessSquare.BuildingBlocks.Application.Validation;
using BusinessSquare.Shared.Resources;
using FluentValidation.Resources;

namespace BusinessSquare.Api.Validation;

/// <summary>Gives FluentValidation its messages from SharedResources, in the language of the request.</summary>
internal sealed class ResourceLanguageManager : ILanguageManager
{
    private static readonly ResourceManager Messages = new(typeof(SharedResources));

    public bool Enabled { get; set; } = true;
    public CultureInfo Culture { get; set; } = null!;

    /// <param name="key">An error code, or the name of a built-in rule.</param>
    public string GetString(string key, CultureInfo? culture = null)
    {
        var language = culture ?? Culture ?? CultureInfo.CurrentUICulture;
        return Messages.GetString(key, language) ?? Messages.GetString(BuiltInRuleCodes.CodeOf(key), language)!;
    }
}
