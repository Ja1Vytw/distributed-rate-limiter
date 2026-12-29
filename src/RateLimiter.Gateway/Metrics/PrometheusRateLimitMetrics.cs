using Prometheus;
using RateLimiter.Application.Abstractions;
using RateLimiter.Infrastructure.Redis;

namespace RateLimiter.Gateway.Metrics;

public sealed class PrometheusRateLimitMetrics : IRateLimitMetrics
{
    private static readonly Counter Allowed = Prometheus.Metrics.CreateCounter(
        "ratelimit_allowed_total",
        "Requests allowed by the rate limiter.");

    private static readonly Counter Rejected = Prometheus.Metrics.CreateCounter(
        "ratelimit_rejected_total",
        "Requests rejected by the rate limiter.");

    private static readonly Counter FailOpen = Prometheus.Metrics.CreateCounter(
        "ratelimit_fail_open_total",
        "Requests forwarded because Redis was unavailable.");

    private static readonly Gauge RedisAvailable = Prometheus.Metrics.CreateGauge(
        "ratelimit_redis_available",
        "1 when Redis is reachable, otherwise 0.");

    private readonly RedisRateLimitMetrics _inner;

    public PrometheusRateLimitMetrics(RedisRateLimitMetrics inner)
    {
        _inner = inner;
    }

    public void RecordAllowed(string clientId, string route)
    {
        Allowed.Inc();
        _inner.RecordAllowed(clientId, route);
    }

    public void RecordRejected(string clientId, string route)
    {
        Rejected.Inc();
        _inner.RecordRejected(clientId, route);
    }

    public void RecordFailOpen(string clientId, string route)
    {
        FailOpen.Inc();
        _inner.RecordFailOpen(clientId, route);
    }

    public RateLimitMetricsSnapshot Snapshot()
    {
        var redisAvailable = _inner.Snapshot().RedisAvailable;
        RedisAvailable.Set(redisAvailable ? 1 : 0);
        return new RateLimitMetricsSnapshot(
            (long)Allowed.Value,
            (long)Rejected.Value,
            (long)FailOpen.Value,
            redisAvailable);
    }
}
