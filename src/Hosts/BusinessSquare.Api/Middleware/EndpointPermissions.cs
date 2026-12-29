using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace BusinessSquare.Api.Middleware;

/// <summary>Reads which permissions an endpoint asks for.</summary>
internal static class EndpointPermissions
{
    public static IReadOnlyList<string> Of(Endpoint? endpoint) =>
        [.. endpoint?.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(x => x.Policy).OfType<string>().Where(Permissions.All.Contains).Distinct() ?? []];
}
