using System.Globalization;

namespace BusinessSquare.Api.Setup;

/// <summary>Messages in English or Arabic, chosen by the Accept-Language header.</summary>
internal static class LocalizationSetup
{
    public static IServiceCollection AddApiLocalization(this IServiceCollection services)
    {
        services.AddLocalization();
        services.AddRequestLocalization(options =>
        {
            CultureInfo[] cultures = [new("en"), new("ar")];
            options.DefaultRequestCulture = new("en");
            options.SupportedCultures = [CultureInfo.InvariantCulture, .. cultures];
            options.SupportedUICultures = cultures;
        });
        return services;
    }
}
