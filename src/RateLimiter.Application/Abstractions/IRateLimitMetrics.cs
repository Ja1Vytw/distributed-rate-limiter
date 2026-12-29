namespace RateLimiter.Application.Abstractions;

public interface IRateLimitMetrics
{
    void RecordAllowed(string clientId, string route);

    void RecordRejected(string clientId, string route);

    void RecordFailOpen(string clientId, string route);

    RateLimitMetricsSnapshot Snapshot();
}

public sealed record RateLimitMetricsSnapshot(
    long Allowed,
    long Rejected,
    long FailOpen,
    bool RedisAvailable);
