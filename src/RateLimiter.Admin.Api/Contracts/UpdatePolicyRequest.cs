using RateLimiter.Domain;

namespace RateLimiter.Admin.Api.Contracts;

public sealed record UpdatePolicyRequest(
    string ClientId,
    string RoutePattern,
    RateLimitAlgorithm Algorithm,
    int Limit,
    int WindowSeconds);
