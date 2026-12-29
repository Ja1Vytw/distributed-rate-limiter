using RateLimiter.Domain;

namespace RateLimiter.Infrastructure.Redis;

internal sealed record PolicyDocument(
    string Id,
    string ClientId,
    string RoutePattern,
    RateLimitAlgorithm Algorithm,
    int Limit,
    int WindowSeconds)
{
    public static PolicyDocument From(RateLimitPolicy policy)
    {
        return new PolicyDocument(
            policy.Id,
            policy.ClientId,
            policy.RoutePattern,
            policy.Algorithm,
            policy.Limit,
            policy.WindowSeconds);
    }

    public RateLimitPolicy ToPolicy()
    {
        return new RateLimitPolicy(Id, ClientId, RoutePattern, Algorithm, Limit, WindowSeconds);
    }
}
