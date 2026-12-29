namespace RateLimiter.Infrastructure.Redis;

internal static class RedisKeys
{
    public const string Policies = "rl:policies";

    public const string MetricsAllowed = "rl:metrics:allowed";

    public const string MetricsRejected = "rl:metrics:rejected";

    public const string MetricsFailOpen = "rl:metrics:failopen";

    public static string TokenBucket(string policyId, string clientId)
    {
        return $"rl:tb:{policyId}:{clientId}";
    }
}
