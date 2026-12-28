using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace BusinessSquare.Api.OpenApi;

/// <summary>Declares the access token, which gives Swagger its Authorize button.</summary>
internal sealed class BearerSecurityTransformer : IOpenApiDocumentTransformer
{
    public const string SchemeName = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken ct)
    {
        document.AddComponent<IOpenApiSecurityScheme>(SchemeName, new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT", Description = "The accessToken returned by sign-in."
        });
        return Task.CompletedTask;
    }
}
