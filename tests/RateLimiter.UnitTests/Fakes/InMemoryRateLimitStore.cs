using RateLimiter.Application.Abstractions;
using RateLimiter.Domain;

namespace RateLimiter.UnitTests.Fakes;

public sealed class InMemoryRateLimitStore : IRateLimitStore
{
    private readonly Dictionary<string, TokenBucketState> _states = new(StringComparer.Ordinal);
    private readonly Func<DateTimeOffset> _clock;

    public InMemoryRateLimitStore(Func<DateTimeOffset>? clock = null)
    {
        _clock = clock ?? (() => DateTimeOffset.UtcNow);
    }

    public Task<RateLimitDecision> ConsumeAsync(
        RateLimitPolicy policy,
        ClientIdentity client,
        CancellationToken cancellationToken)
    {
        var key = $"{policy.Id}:{client.Value}";
        var now = _clock();
        var state = _states.TryGetValue(key, out var existing)
            ? existing
            : TokenBucket.CreateFull(policy, now);

        var result = TokenBucket.Consume(policy, state, now);
        _states[key] = result.State;
        return Task.FromResult(result.Decision);
    }
}
