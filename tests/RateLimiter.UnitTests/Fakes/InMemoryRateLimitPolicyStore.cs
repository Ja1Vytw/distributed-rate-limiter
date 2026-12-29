using RateLimiter.Application.Abstractions;
using RateLimiter.Domain;

namespace RateLimiter.UnitTests.Fakes;

public sealed class InMemoryRateLimitPolicyStore : IRateLimitPolicyStore
{
    private readonly List<RateLimitPolicy> _policies;

    public InMemoryRateLimitPolicyStore(IEnumerable<RateLimitPolicy>? policies = null)
    {
        _policies = policies?.ToList() ?? [];
    }

    public Task<IReadOnlyList<RateLimitPolicy>> ListAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<RateLimitPolicy>>(_policies.ToArray());
    }

    public Task<RateLimitPolicy?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var policy = _policies.FirstOrDefault(item => item.Id == id);
        return Task.FromResult(policy);
    }

    public Task<RateLimitPolicy?> ResolveAsync(string clientId, string route, CancellationToken cancellationToken)
    {
        var policy = _policies.FirstOrDefault(item => item.Matches(clientId, route));
        return Task.FromResult(policy);
    }

    public Task UpsertAsync(RateLimitPolicy policy, CancellationToken cancellationToken)
    {
        var index = _policies.FindIndex(item => item.Id == policy.Id);
        if (index >= 0)
        {
            _policies[index] = policy;
        }
        else
        {
            _policies.Add(policy);
        }

        return Task.CompletedTask;
    }
}
