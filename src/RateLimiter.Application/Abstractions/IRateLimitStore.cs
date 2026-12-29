using RateLimiter.Domain;

namespace RateLimiter.Application.Abstractions;

public interface IRateLimitStore
{
    Task<RateLimitDecision> ConsumeAsync(
        RateLimitPolicy policy,
        ClientIdentity client,
        CancellationToken cancellationToken);
}
