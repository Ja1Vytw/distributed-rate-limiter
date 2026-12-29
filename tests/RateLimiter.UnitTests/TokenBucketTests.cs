using RateLimiter.Domain;

namespace RateLimiter.UnitTests;

public sealed class TokenBucketTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Consume_AllowsRequestsUntilLimitIsReached()
    {
        var policy = CreatePolicy(limit: 2, windowSeconds: 10);
        var state = TokenBucket.CreateFull(policy, Now);

        var first = TokenBucket.Consume(policy, state, Now);
        var second = TokenBucket.Consume(policy, first.State, Now);
        var third = TokenBucket.Consume(policy, second.State, Now);

        Assert.True(first.Decision.Allowed);
        Assert.Equal(1, first.Decision.Remaining);
        Assert.True(second.Decision.Allowed);
        Assert.Equal(0, second.Decision.Remaining);
        Assert.False(third.Decision.Allowed);
        Assert.Equal(0, third.Decision.Remaining);
        Assert.True(third.Decision.RetryAfterSeconds >= 1);
    }

    [Fact]
    public void Consume_RefillsTokensAfterElapsedWindow()
    {
        var policy = CreatePolicy(limit: 2, windowSeconds: 10);
        var state = TokenBucket.CreateFull(policy, Now);

        var first = TokenBucket.Consume(policy, state, Now);
        var second = TokenBucket.Consume(policy, first.State, Now);
        var denied = TokenBucket.Consume(policy, second.State, Now);
        var afterRefill = TokenBucket.Consume(policy, denied.State, Now.AddSeconds(5));

        Assert.False(denied.Decision.Allowed);
        Assert.True(afterRefill.Decision.Allowed);
        Assert.Equal(0, afterRefill.Decision.Remaining);
    }

    [Fact]
    public void Consume_DoesNotExceedCapacityWhenIdle()
    {
        var policy = CreatePolicy(limit: 2, windowSeconds: 10);
        var state = TokenBucket.CreateFull(policy, Now);

        var result = TokenBucket.Consume(policy, state, Now.AddMinutes(5));

        Assert.True(result.Decision.Allowed);
        Assert.Equal(1, result.Decision.Remaining);
    }

    private static RateLimitPolicy CreatePolicy(int limit, int windowSeconds)
    {
        return new RateLimitPolicy("demo-default", "demo", "/demo/*", RateLimitAlgorithm.TokenBucket, limit, windowSeconds);
    }
}
