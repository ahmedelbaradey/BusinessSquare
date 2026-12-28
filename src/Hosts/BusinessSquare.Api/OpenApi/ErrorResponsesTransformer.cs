using BusinessSquare.BuildingBlocks.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi;

namespace BusinessSquare.Api.OpenApi;

/// <summary>Documents the errors an operation can answer with. The integration tests hold the API to this list.</summary>
internal sealed class ErrorResponsesTransformer : IOpenApiOperationTransformer
{
    private const string SchemaName = "ErrorResponse";

    public async Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken ct)
    {
        var document = context.Document!;
        if (document.Components?.Schemas?.ContainsKey(SchemaName) != true)
            document.AddComponent<IOpenApiSchema>(SchemaName, await context.GetOrCreateSchemaAsync(typeof(BaseResponse<object>), null, ct));

        operation.Responses ??= [];
        foreach (var (status, description) in ErrorsOf(operation, context))
            operation.Responses.TryAdd(status.ToString(), new OpenApiResponse
            {
                Description = description,
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["application/json"] = new() { Schema = new OpenApiSchemaReference(SchemaName, document) }
                }
            });
    }

    private static IEnumerable<(int Status, string Description)> ErrorsOf(OpenApiOperation operation, OpenApiOperationTransformerContext context)
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        var hasId = operation.Parameters?.Any(x => x.In == ParameterLocation.Path) == true;
        var hasFilters = operation.Parameters?.Any(x => x.In == ParameterLocation.Query) == true;
        var hasBody = operation.RequestBody is not null;
        var changesData = context.Description.HttpMethod != HttpMethods.Get;

        if (hasBody || hasFilters) yield return (400, "The request cannot be read.");
        yield return (401, "Not signed in, or the credentials or token are not valid.");
        if (metadata.OfType<IAuthorizeData>().Any(x => x.Policy is not null)) yield return (403, "Your roles do not allow this.");
        if (hasId || hasBody) yield return (404, "It does not exist, or is outside your organizations.");
        if (hasBody || (changesData && hasId)) yield return (409, "It was changed by someone else, or the code is already in use.");
        if (hasBody) yield return (415, "The content type is not supported.");
        if (operation.RequestBody?.Content?.ContainsKey("multipart/form-data") == true) yield return (413, "The file is too large.");
        if (hasBody || hasFilters || (changesData && hasId)) yield return (422, "A field is not valid, or a business rule forbids it.");
        if (metadata.OfType<EnableRateLimitingAttribute>().Any()) yield return (429, "Too many attempts; wait a minute.");
        yield return (500, "Unexpected error.");
        yield return (503, "The database or file storage is temporarily unavailable.");
    }
}
