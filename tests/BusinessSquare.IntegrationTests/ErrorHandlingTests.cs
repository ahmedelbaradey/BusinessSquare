using System.Text;
using System.Text.Json;
using Xunit;

namespace BusinessSquare.IntegrationTests;

/// <summary>Every failure, whatever its origin, answers with the envelope, a code and a message in the caller's language.</summary>
public class ErrorHandlingTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Validation_messages_are_localized_and_carry_a_code()
    {
        var body = new { floorId = Guid.Empty, code = "bad code!", details = new { type = "PrivateOffice", areaSqm = -1, capacity = 20_000 } };
        var arabic = FieldsOf(await (await InArabicAsync()).PostAsync("units", body));
        Assert.Equal(("validation.required", "هذا الحقل مطلوب."), arabic["floorId"]);
        Assert.Equal(("validation.code_format", "استخدم حروفًا إنجليزية وأرقامًا وشرطات فقط."), arabic["code"]);
        Assert.Equal(("validation.too_small", "أدخل قيمة أكبر من 0."), arabic["details.areaSqm"]);
        Assert.Equal(("validation.out_of_range", "أدخل قيمة من 1 إلى 10000."), arabic["details.capacity"]);

        var english = FieldsOf(await api.Admin.PostAsync("units", body));
        Assert.Equal(("validation.required", "This field is required."), english["floorId"]);
    }

    [Fact]
    public async Task Business_errors_are_localized()
    {
        var result = await (await InArabicAsync()).GetAsync($"units/{Guid.NewGuid()}");
        Assert.Equal((404, "unit.not_found", "الوحدة غير موجودة."), (result.Status, result.Code, result.Message));
    }

    [Fact]
    public async Task A_value_of_the_wrong_type_names_its_field()
    {
        var fields = FieldsOf(await (await InArabicAsync()).GetAsync("units?type=Castle"));
        Assert.Equal(("validation.invalid_value", "هذه القيمة غير صحيحة."), fields["Type"]);
    }

    [Theory]
    [InlineData("PATCH", "units", "application/json", 405, "common.method_not_allowed")]
    [InlineData("POST", "units", "text/plain", 415, "common.unsupported_media_type")]
    [InlineData("GET", "castles", null, 404, "common.not_found")]
    [InlineData("POST", "units", "application/json", 400, "common.invalid_request")]
    public async Task Requests_the_framework_refuses_use_the_envelope_too(string method, string path, string? contentType, int status, string code)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), $"/api/v1/{path}");
        if (contentType is not null) request.Content = new StringContent("{ not json", Encoding.UTF8, contentType);
        var response = await api.Admin.Http.SendAsync(request);
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal((status, code), ((int)response.StatusCode, body.GetProperty("code").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("message").GetString()));
    }

    [Fact]
    public async Task A_storage_failure_is_a_temporary_problem_not_a_crash()
    {
        var unit = await api.NewUnitAsync((await api.NewFloorAsync(await api.NewCompanyAsync())).Floor);
        api.BreakStorage();
        var form = new MultipartFormDataContent { { new StringContent("FloorPlan"), "kind" }, { new ByteArrayContent("%PDF-1.7"u8.ToArray()), "file", "plan.pdf" } };
        var result = await api.Admin.PostAsync($"units/{unit}/media", form);
        Assert.Equal((503, "common.storage_unavailable"), (result.Status, result.Code));
        Assert.Equal(0, (await api.Admin.GetAsync($"units/{unit}")).Data.GetProperty("media").GetArrayLength());
    }

    private async Task<ApiClient> InArabicAsync()
    {
        var client = await api.SignInAsync(ApiFactory.AdminEmail);
        client.Http.DefaultRequestHeaders.AcceptLanguage.ParseAdd("ar-EG");
        return client;
    }

    private static Dictionary<string, (string?, string?)> FieldsOf(ApiResult result) => result.Body.GetProperty("errors").EnumerateArray()
        .ToDictionary(x => x.GetProperty("field").GetString()!, x => (x.GetProperty("code").GetString(), x.GetProperty("message").GetString()));
}
