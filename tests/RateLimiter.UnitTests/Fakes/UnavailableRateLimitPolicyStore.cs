using RateLimiter.Application.Abstractions;
using RateLimiter.Domain;

namespace RateLimiter.UnitTests.Fakes;

public sealed class UnavailableRateLimitPolicyStore : IRateLimitPolicyStore
{
    public Task<IReadOnlyList<RateLimitPolicy>> ListAsync(CancellationToken cancellationToken)
    {
        throw new RateLimitUnavailableException("Redis is unavailable.", new InvalidOperationException("offline"));
    }

    public Task<RateLimitPolicy?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        throw new RateLimitUnavailableException("Redis is unavailable.", new InvalidOperationException("offline"));
    }

    public Task<RateLimitPolicy?> ResolveAsync(string clientId, string route, CancellationToken cancellationToken)
    {
        throw new RateLimitUnavailableException("Redis is unavailable.", new InvalidOperationException("offline"));
    }

    public Task UpsertAsync(RateLimitPolicy policy, CancellationToken cancellationToken)
    {
        throw new RateLimitUnavailableException("Redis is unavailable.", new InvalidOperationException("offline"));
    }
}
