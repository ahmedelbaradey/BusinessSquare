using BusinessSquare.Api.OpenApi;

namespace BusinessSquare.Api.Setup;

/// <summary>Makes the API description complete enough to use from Swagger and to test against.</summary>
internal static class OpenApiSetup
{
    public static IServiceCollection AddApiDescription(this IServiceCollection services) => services.AddOpenApi(options =>
    {
        options.AddDocumentTransformer<ApiInformationTransformer>();
        options.AddDocumentTransformer<BearerSecurityTransformer>();
        options.AddOperationTransformer<OperationIdTransformer>();
        options.AddOperationTransformer<ErrorResponsesTransformer>();
        options.AddOperationTransformer<BearerRequirementTransformer>();
    });
}
