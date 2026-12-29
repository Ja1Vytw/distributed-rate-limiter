using RateLimiter.Application.Abstractions;

namespace RateLimiter.UnitTests.Fakes;

public sealed class InMemoryRateLimitMetrics : IRateLimitMetrics
{
    public long Allowed { get; private set; }

    public long Rejected { get; private set; }

    public long FailOpen { get; private set; }

    public void RecordAllowed(string clientId, string route)
    {
        Allowed++;
    }

    public void RecordRejected(string clientId, string route)
    {
        Rejected++;
    }

    public void RecordFailOpen(string clientId, string route)
    {
        FailOpen++;
    }

    public RateLimitMetricsSnapshot Snapshot()
    {
        return new RateLimitMetricsSnapshot(Allowed, Rejected, FailOpen, true);
    }
}
