using RateLimiter.Application.Abstractions;
using RateLimiter.Domain;

namespace RateLimiter.Application.Policies;

public sealed class PolicyService(IRateLimitPolicyStore policyStore)
{
    public Task<IReadOnlyList<RateLimitPolicy>> ListAsync(CancellationToken cancellationToken)
    {
        return policyStore.ListAsync(cancellationToken);
    }

    public async Task<RateLimitPolicy> UpdateAsync(
        string id,
        string clientId,
        string routePattern,
        RateLimitAlgorithm algorithm,
        int limit,
        int windowSeconds,
        CancellationToken cancellationToken)
    {
        var existing = await policyStore.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Policy '{id}' was not found.");

        var updated = new RateLimitPolicy(
            existing.Id,
            clientId,
            routePattern,
            algorithm,
            limit,
            windowSeconds);

        await policyStore.UpsertAsync(updated, cancellationToken);
        return updated;
    }
}
