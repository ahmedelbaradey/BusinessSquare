using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using BusinessSquare.IntegrationTests.Samples;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>Sends requests that should never have been sent. The API may refuse them, in Arabic and with a code, but must never break.</summary>
public abstract class HostileRequests(ApiFactory api) : IClassFixture<ApiFactory>
{
    protected ApiFactory Api => api;

    protected async Task<HttpStatusCode> SendAsync(string method, string path, string? body, string what, List<string> broken)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), $"/api/v1/{path}");
        request.Headers.AcceptLanguage.ParseAdd("ar");
        if (body is not null) request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        using var response = await api.Admin.Http.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        if (Problem((int)response.StatusCode, text) is { } problem) broken.Add($"{what}: {(int)response.StatusCode} {problem} {Short(text)}");
        return response.StatusCode;
    }

    private static string? Problem(int status, string text)
    {
        if (status >= 500) return "crashed";
        if (!text.StartsWith('{')) return "no envelope";
        var body = JsonDocument.Parse(text).RootElement;
        if (status < 400) return null;
        return body.GetProperty("errors").EnumerateArray().Append(body).All(Explained) ? null : "no code or no Arabic message";
    }

    private static bool Explained(JsonElement error) =>
        !string.IsNullOrEmpty(error.GetProperty("code").GetString()) && error.GetProperty("message").GetString()!.Any(x => x is >= '\u0600' and <= '\u06ff');

    protected static string Short(string text) => text.Length > 160 ? text[..160] + "…" : text;
}
