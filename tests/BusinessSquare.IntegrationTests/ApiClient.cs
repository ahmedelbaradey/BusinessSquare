using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Calls the API, and holds every answer to the published description.</summary>
public sealed class ApiClient(HttpClient http)
{
    public HttpClient Http => http;
    public string RefreshToken { get; set; } = "";

    public void UseToken(string token) => http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    public Task<ApiResult> GetAsync(string path) => SendAsync(HttpMethod.Get, path, null);
    public Task<ApiResult> PostAsync(string path, object? body = null) => SendAsync(HttpMethod.Post, path, body);
    public Task<ApiResult> PutAsync(string path, object body) => SendAsync(HttpMethod.Put, path, body);
    public Task<ApiResult> DeleteAsync(string path) => SendAsync(HttpMethod.Delete, path, null);

    public async Task<Guid> CreateAsync(string path, object body)
    {
        var result = await PostAsync(path, body);
        Assert.True(result.Status == 201, $"POST {path}: {result.Status} {result.Body}");
        return result.Data.GetGuid();
    }

    public async Task<ApiResult> SendAsync(HttpMethod method, string path, object? body)
    {
        using var request = new HttpRequestMessage(method, $"/api/v1/{path}");
        if (body is not null) request.Content = body as HttpContent ?? JsonContent.Create(body);
        using var response = await http.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        var status = (int)response.StatusCode;
        CallLog.Record(method.Method, path, status);
        Assert.True(text.StartsWith('{'), $"{method} {path}: {status} without an envelope: {text}");
        Assert.True(ApiDescription.Saved.Documents(method.Method, path, status), $"{method} {path} answered {status}, which its description does not mention");
        return new ApiResult(status, JsonDocument.Parse(text).RootElement);
    }
}
