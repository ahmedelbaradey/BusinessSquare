using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace BusinessSquare.Api.OpenApi;

/// <summary>Titles the document and leaves out server addresses, which differ per environment.</summary>
internal sealed class ApiInformationTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken ct)
    {
        document.Info = new OpenApiInfo
        {
            Title = "Business Square API",
            Version = "v1",
            Description = "Every answer uses the same envelope: `succeeded`, a stable error `code`, a `message` in the language of "
                + "`Accept-Language` (en or ar), and `data`. Sign in with `POST /api/v1/auth/sign-in` and authorize with the access token."
        };
        document.Servers = [];
        return Task.CompletedTask;
    }
}
