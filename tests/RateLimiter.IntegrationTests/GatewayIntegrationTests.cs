using System.Net;
using System.Net.Http.Json;
using RateLimiter.IntegrationTests.Support;

namespace RateLimiter.IntegrationTests;

public sealed class GatewayIntegrationTests : IClassFixture<RateLimiterClusterFixture>
{
    private readonly RateLimiterClusterFixture _fixture;

    public GatewayIntegrationTests(RateLimiterClusterFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Health_ReportsGatewayStatus()
    {
        var response = await _fixture.GatewayClient.GetAsync("/health");
        var payload = await response.Content.ReadFromJsonAsync<HealthPayload>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("gateway", payload.Service);
        Assert.Contains(payload.Status, new[] { "healthy", "degraded" });
    }

    [Fact]
    public async Task Metrics_ExposesPrometheusCounters()
    {
        var body = await _fixture.GatewayClient.GetStringAsync("/metrics");

        Assert.Contains("ratelimit_allowed_total", body);
        Assert.Contains("ratelimit_rejected_total", body);
        Assert.Contains("ratelimit_fail_open_total", body);
        Assert.Contains("ratelimit_redis_available", body);
    }

    [Fact]
    public async Task DemoPing_ReturnsSuccessThroughGateway()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/demo/ping");
        request.Headers.Add("X-Api-Key", "smoke");

        var response = await _fixture.GatewayClient.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        if (!RedisProbe.IsAvailable())
        {
            Assert.Equal("true", response.Headers.GetValues("X-RateLimit-Fail-Open").Single());
        }
    }

    [Fact]
    public async Task MetricsSummary_ReportsGatewayDecisions()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/demo/ping");
        request.Headers.Add("X-Api-Key", "smoke");
        var ping = await _fixture.GatewayClient.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, ping.StatusCode);

        var summary = await _fixture.GatewayClient.GetFromJsonAsync<MetricsSummaryPayload>("/api/metrics/summary");

        Assert.NotNull(summary);
        if (!RedisProbe.IsAvailable())
        {
            Assert.False(summary.RedisAvailable);
            Assert.True(summary.FailOpen > 0);
        }
    }

    [Fact]
    public async Task AdminPolicies_AreReachableThroughGateway()
    {
        var response = await _fixture.GatewayClient.GetAsync("/api/policies");

        if (RedisProbe.IsAvailable())
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return;
        }

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [RedisFact]
    public async Task DemoPing_ReturnsTooManyRequestsAfterQuota()
    {
        HttpResponseMessage? limited = null;
        for (var index = 0; index < 11; index++)
        {
            limited?.Dispose();
            using var request = new HttpRequestMessage(HttpMethod.Get, "/demo/ping");
            request.Headers.Add("X-Api-Key", "demo");
            limited = await _fixture.GatewayClient.SendAsync(request);
        }

        Assert.NotNull(limited);
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.True(limited.Headers.Contains("Retry-After"));
        limited.Dispose();
    }

    [Fact]
    public async Task Cors_AllowsAngularOrigin()
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/health");
        request.Headers.Add("Origin", "http://localhost:4200");
        request.Headers.Add("Access-Control-Request-Method", "GET");

        var response = await _fixture.GatewayClient.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("http://localhost:4200", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
    }

    private sealed record HealthPayload(string Status, string Service, bool RedisAvailable);

    private sealed record MetricsSummaryPayload(
        long Allowed,
        long Rejected,
        long FailOpen,
        bool RedisAvailable);
}
