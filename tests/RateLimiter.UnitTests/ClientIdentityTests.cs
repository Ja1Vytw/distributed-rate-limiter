using RateLimiter.Domain;

namespace RateLimiter.UnitTests;

public sealed class ClientIdentityTests
{
    [Fact]
    public void From_PrefersApiKeyOverIp()
    {
        var identity = ClientIdentity.From("demo", "127.0.0.1");

        Assert.Equal("demo", identity.Value);
    }

    [Fact]
    public void From_FallsBackToIpWhenApiKeyIsMissing()
    {
        var identity = ClientIdentity.From(" ", "10.0.0.8");

        Assert.Equal("10.0.0.8", identity.Value);
    }

    [Fact]
    public void From_UsesAnonymousWhenNoIdentifierExists()
    {
        var identity = ClientIdentity.From(null, null);

        Assert.Equal("anonymous", identity.Value);
    }
}
