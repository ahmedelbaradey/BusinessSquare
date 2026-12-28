using System.Text.Json;

namespace BusinessSquare.IntegrationTests;

public sealed record ApiResult(int Status, JsonElement Body)
{
    public JsonElement Data => Body.GetProperty("data");
    public string? Code => Body.GetProperty("code").GetString();
    public string? Message => Body.GetProperty("message").GetString();
    public int Total => Data.GetProperty("totalCount").GetInt32();
    public uint Version => Data.GetProperty("version").GetUInt32();
}
