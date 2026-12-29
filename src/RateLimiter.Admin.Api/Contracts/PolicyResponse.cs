using RateLimiter.Domain;

namespace RateLimiter.Admin.Api.Contracts;

public sealed record PolicyResponse(
    string Id,
    string ClientId,
    string RoutePattern,
    RateLimitAlgorithm Algorithm,
    int Limit,
    int WindowSeconds)
{
    public static PolicyResponse From(RateLimitPolicy policy)
    {
        return new PolicyResponse(
            policy.Id,
            policy.ClientId,
            policy.RoutePattern,
            policy.Algorithm,
            policy.Limit,
            policy.WindowSeconds);
    }
}
