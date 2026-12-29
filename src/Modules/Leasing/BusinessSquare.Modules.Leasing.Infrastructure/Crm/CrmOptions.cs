namespace BusinessSquare.Modules.Leasing.Infrastructure.Crm;

/// <summary>The "Crm" section of the settings.</summary>
public sealed class CrmOptions
{
    public const string Section = "Crm";

    public CrmProvider Provider { get; init; }

    /// <summary>How often to look for requests to send. Zero turns the background job off.</summary>
    public double CheckEverySeconds { get; init; } = 5;

    /// <summary>How long to wait after the first failure, the second and so on. The last one repeats.</summary>
    public int[] RetryAfterSeconds { get; init; } = [];

    public TimeSpan WaitAfter(int failuresBefore) =>
        TimeSpan.FromSeconds(RetryAfterSeconds.Length == 0 ? 60 : RetryAfterSeconds[Math.Min(failuresBefore, RetryAfterSeconds.Length - 1)]);
}
