using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace BusinessSquare.Api.Setup;

/// <summary>Behind a reverse proxy or the portals' servers, list their addresses so the real client address is used.</summary>
internal static class ReverseProxySetup
{
    public static IServiceCollection AddTrustedProxies(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            foreach (var proxy in configuration.GetSection("TrustedProxies").Get<string[]>() ?? [])
                options.KnownProxies.Add(IPAddress.Parse(proxy));
        });
        return services;
    }
}
