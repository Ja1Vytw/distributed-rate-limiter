using RateLimiter.Application.RateLimiting;
using RateLimiter.Domain;
using RateLimiter.UnitTests.Fakes;

namespace RateLimiter.UnitTests;

public sealed class RateLimitEvaluatorTests
{
    [Fact]
    public async Task EvaluateAsync_RejectsWhenPolicyLimitIsExceeded()
    {
        var now = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var policy = new RateLimitPolicy("demo-default", "demo", "/demo/*", RateLimitAlgorithm.TokenBucket, 2, 10);
        var metrics = new InMemoryRateLimitMetrics();
        var evaluator = new RateLimitEvaluator(
            new InMemoryRateLimitPolicyStore([policy]),
            [new TokenBucketRateLimitAlgorithm(new InMemoryRateLimitStore(() => now))],
            metrics);
        var client = ClientIdentity.From("demo", "127.0.0.1");

        var first = await evaluator.EvaluateAsync(client, "/demo/ping", CancellationToken.None);
        var second = await evaluator.EvaluateAsync(client, "/demo/ping", CancellationToken.None);
        var third = await evaluator.EvaluateAsync(client, "/demo/ping", CancellationToken.None);

        Assert.True(first.Allowed);
        Assert.True(second.Allowed);
        Assert.False(third.Allowed);
        Assert.Equal(2, metrics.Allowed);
        Assert.Equal(1, metrics.Rejected);
    }

    [Fact]
    public async Task EvaluateAsync_AllowsUnmatchedRoutesWithoutConsumingQuota()
    {
        var policy = new RateLimitPolicy("demo-default", "demo", "/demo/*", RateLimitAlgorithm.TokenBucket, 1, 10);
        var evaluator = new RateLimitEvaluator(
            new InMemoryRateLimitPolicyStore([policy]),
            [new TokenBucketRateLimitAlgorithm(new InMemoryRateLimitStore())],
            new InMemoryRateLimitMetrics());

        var decision = await evaluator.EvaluateAsync(ClientIdentity.From("demo", null), "/health", CancellationToken.None);

        Assert.True(decision.Allowed);
        Assert.Equal(0, decision.Limit);
    }

    [Fact]
    public async Task EvaluateAsync_FailOpensWhenPolicyStoreIsUnavailable()
    {
        var metrics = new InMemoryRateLimitMetrics();
        var evaluator = new RateLimitEvaluator(
            new UnavailableRateLimitPolicyStore(),
            [new TokenBucketRateLimitAlgorithm(new InMemoryRateLimitStore())],
            metrics);

        var decision = await evaluator.EvaluateAsync(
            ClientIdentity.From("demo", null),
            "/demo/ping",
            CancellationToken.None);

        Assert.True(decision.Allowed);
        Assert.True(decision.FailOpen);
        Assert.Equal(1, metrics.FailOpen);
    }
}
