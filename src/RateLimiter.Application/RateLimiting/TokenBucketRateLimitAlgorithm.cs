using RateLimiter.Application.Abstractions;
using RateLimiter.Domain;

namespace RateLimiter.Application.RateLimiting;

public sealed class TokenBucketRateLimitAlgorithm(IRateLimitStore store) : IRateLimitAlgorithm
{
    public RateLimitAlgorithm Algorithm => RateLimitAlgorithm.TokenBucket;

    public Task<RateLimitDecision> EvaluateAsync(
        RateLimitPolicy policy,
        ClientIdentity client,
        CancellationToken cancellationToken)
    {
        return store.ConsumeAsync(policy, client, cancellationToken);
    }
}
