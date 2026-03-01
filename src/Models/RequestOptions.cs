namespace NDB.Http.Models;
public sealed class RequestOptions
{
    public TimeSpan? Timeout { get; init; }
    public int RetryCount { get; init; } = 0;
    public TimeSpan? RetryDelay { get; init; }
    public bool UseExponentialBackoff { get; init; } = true;
}