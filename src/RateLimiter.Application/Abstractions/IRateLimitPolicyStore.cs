using RateLimiter.Domain;

namespace RateLimiter.Application.Abstractions;

public interface IRateLimitPolicyStore
{
    Task<IReadOnlyList<RateLimitPolicy>> ListAsync(CancellationToken cancellationToken);

    Task<RateLimitPolicy?> GetByIdAsync(string id, CancellationToken cancellationToken);

    Task<RateLimitPolicy?> ResolveAsync(string clientId, string route, CancellationToken cancellationToken);

    Task UpsertAsync(RateLimitPolicy policy, CancellationToken cancellationToken);
}
