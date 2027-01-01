namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>The "SpaceRequests" section of the settings.</summary>
internal sealed class SpaceRequestOptions
{
    public const string Section = "SpaceRequests";

    /// <summary>The code of the company that takes requests for any suitable space. When empty, the first company that was added.</summary>
    public string? CompanyCode { get; init; }
}
