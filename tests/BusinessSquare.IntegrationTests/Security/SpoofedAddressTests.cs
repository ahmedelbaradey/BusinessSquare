using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>The limit on sign-in attempts counts by address, so a caller must not be able to make one up.</summary>
public class SpoofedAddressTests(ThrottledApiFactory api) : IClassFixture<ThrottledApiFactory>
{
    [Theory]
    [InlineData("203.0.113.5", true)] // someone on the internet
    [InlineData("127.0.0.1", false)] // the portal's own server, which is trusted to name the real client
    public async Task Only_a_trusted_proxy_may_name_the_client(string caller, bool limited)
    {
        using var server = api.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton<IStartupFilter>(new CallsFrom(caller))));
        var http = server.CreateClient();
        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 8; i++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/sign-in") { Content = JsonContent.Create(new { email = "x@test.local", password = "x" }) };
            request.Headers.Add("X-Forwarded-For", $"198.51.100.{i}");
            statuses.Add((await http.SendAsync(request)).StatusCode);
        }
        Assert.Equal(limited, statuses.Contains(HttpStatusCode.TooManyRequests));
    }

    private sealed class CallsFrom(string address) : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((context, rest) =>
            {
                context.Connection.RemoteIpAddress = IPAddress.Parse(address);
                return rest(context);
            });
            next(app);
        };
    }
}
