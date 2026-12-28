using System.Text.Json;
using System.Text.Json.Serialization;

namespace BusinessSquare.Api.Setup;

/// <summary>Enums travel as text and numbers as numbers, in responses and in the OpenAPI document alike.</summary>
internal static class JsonSetup
{
    public static IServiceCollection AddApiJson(this IServiceCollection services)
    {
        services.AddControllers().AddJsonOptions(options => Configure(options.JsonSerializerOptions));
        services.ConfigureHttpJsonOptions(options => Configure(options.SerializerOptions)); // read by the OpenAPI generator
        return services;
    }

    private static void Configure(JsonSerializerOptions options)
    {
        options.Converters.Add(new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false));
        options.NumberHandling = JsonNumberHandling.Strict;
    }
}
