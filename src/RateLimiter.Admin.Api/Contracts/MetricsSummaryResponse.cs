using RateLimiter.Application.Abstractions;

namespace RateLimiter.Admin.Api.Contracts;

public sealed record MetricsSummaryResponse(
    long Allowed,
    long Rejected,
    long FailOpen,
    bool RedisAvailable)
{
    public static MetricsSummaryResponse From(RateLimitMetricsSnapshot snapshot)
    {
        return new MetricsSummaryResponse(
            snapshot.Allowed,
            snapshot.Rejected,
            snapshot.FailOpen,
            snapshot.RedisAvailable);
    }
}
