using RateLimiter.Domain;

namespace RateLimiter.Application.Abstractions;

public interface IRateLimitAlgorithm
{
    RateLimitAlgorithm Algorithm { get; }

    Task<RateLimitDecision> EvaluateAsync(
        RateLimitPolicy policy,
        ClientIdentity client,
        CancellationToken cancellationToken);
}
