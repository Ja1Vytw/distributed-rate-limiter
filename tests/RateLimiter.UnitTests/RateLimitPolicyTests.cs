using RateLimiter.Domain;

namespace RateLimiter.UnitTests;

public sealed class RateLimitPolicyTests
{
    [Theory]
    [InlineData("/demo/ping", true)]
    [InlineData("/demo/orders", true)]
    [InlineData("/health", false)]
    [InlineData("/api/policies", false)]
    public void Matches_AppliesPrefixForWildcardRoutes(string route, bool expected)
    {
        var policy = new RateLimitPolicy("demo-default", "demo", "/demo/*", RateLimitAlgorithm.TokenBucket, 10, 10);

        Assert.Equal(expected, policy.Matches("demo", route));
    }

    [Fact]
    public void Matches_RejectsDifferentClient()
    {
        var policy = new RateLimitPolicy("demo-default", "demo", "/demo/*", RateLimitAlgorithm.TokenBucket, 10, 10);

        Assert.False(policy.Matches("acme", "/demo/ping"));
    }
}
