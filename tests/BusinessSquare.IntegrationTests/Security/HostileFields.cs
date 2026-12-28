using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using BusinessSquare.IntegrationTests.Samples;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

/// <summary>Puts bad values in every field of a request, one at a time.</summary>
public abstract class HostileFields(ApiFactory api) : HostileRequests(api)
{
    private static readonly string[] BadValues =
    [
        "null", "\"\"", "\"   \"", "true", "0", "-1", "1.5", "2147483648", "1e28", "1e400", "[]", "{}", "[null]", "[[]]", "[\"\"]", "[\"x\",\"x\"]",
        "\"\\u0000\"", "\"a\\u0000b\"", "[\"\\u0000\"]", "\"\\ud800\"", "\"\\u202e\\ufeff\\u200b\"", "\"👩‍👩‍👧‍👦\"", "\"a\\u0000@test.local\"", "\"NaN\"", "\"0001-01-01\"",
        "\"9999-12-31\"", "\"2026-02-30\"", "\"00000000-0000-0000-0000-000000000000\"", "\"' OR 1=1; DROP TABLE x --\"", "\"%\""
    ];

    protected async Task TryEveryFieldAsync(string operation)
    {
        var world = await World.CreateAsync(Api);
        var (method, template) = (operation.Split(' ')[0], operation.Split(' ')[1]);
        var path = world.Path(template);
        var broken = new List<string>();
        uint? version = null;
        foreach (var field in RequestSamples.Fields(RequestSamples.Body(operation, world, "X")).ToList())
        foreach (var value in BadValues.Append($"\"{new string('x', 20_000)}\""))
        {
            version ??= await VersionAsync(world, template);
            var body = RequestSamples.Body(operation, world, Api.Unique("H"), version.Value).With(field, "?");
            var status = await SendAsync(method, path, body.ToJsonString().Replace("\"?\"", value), $"{field} = {Short(value)}", broken);
            if ((int)status < 300) version = null; // it changed the record
        }
        Assert.True(broken.Count == 0, $"{operation}\n{string.Join('\n', broken)}");
    }

    /// <summary>The current version of the record a request changes, so that the bad value reaches the database.</summary>
    private async Task<uint> VersionAsync(World w, string template)
    {
        var operation = RequestSamples.Operations.First(x => x.EndsWith($" {template}"));
        if (!RequestSamples.Body(operation, w, "X").ContainsKey("version")) return 0;
        var property = (await Api.Admin.GetAsync($"properties/{w.Property}")).Data;
        var record = template switch
        {
            _ when template.Contains("buildingId") => property.GetProperty("buildings")[0],
            _ when template.Contains("floorId") => property.GetProperty("buildings")[0].GetProperty("floors")[0],
            _ when template.Contains("ownershipId") => (await Api.Admin.GetAsync($"properties/{w.Property}/ownerships")).Data[0],
            _ when template.Contains("agreementId") => (await Api.Admin.GetAsync($"properties/{w.Property}/agreements")).Data[0],
            _ => (await Api.Admin.GetAsync(string.Join('/', w.Path(template).Split('/')[..2]))).Data
        };
        return record.GetProperty("version").GetUInt32();
    }
}
