namespace RateLimiter.IntegrationTests.Support;

public sealed class RateLimiterClusterFixture : IAsyncLifetime
{
    private ProcessHost? _demo;
    private ProcessHost? _admin;
    private ProcessHost? _gateway;

    public HttpClient GatewayClient { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        var redisConnection = RedisProbe.IsAvailable() ? "localhost:6379" : "localhost:6399";
        var demoPort = FreePort.Next();
        var adminPort = FreePort.Next();
        var gatewayPort = FreePort.Next();

        _demo = await ProcessHost.StartAsync(
            "RateLimiter.DemoBackend.dll",
            "RateLimiter.DemoBackend",
            $"http://127.0.0.1:{demoPort}");
        _admin = await ProcessHost.StartAsync(
            "RateLimiter.Admin.Api.dll",
            "RateLimiter.Admin.Api",
            $"http://127.0.0.1:{adminPort}",
            new Dictionary<string, string>
            {
                ["Redis__ConnectionString"] = redisConnection,
            });
        _gateway = await ProcessHost.StartAsync(
            "RateLimiter.Gateway.dll",
            "RateLimiter.Gateway",
            $"http://127.0.0.1:{gatewayPort}",
            new Dictionary<string, string>
            {
                ["Redis__ConnectionString"] = redisConnection,
                ["ReverseProxy__Clusters__demo__Destinations__demo__Address"] = $"{_demo.Address}/",
                ["ReverseProxy__Clusters__admin__Destinations__admin__Address"] = $"{_admin.Address}/",
            });

        GatewayClient = new HttpClient { BaseAddress = new Uri(_gateway.Address) };
    }

    public async Task DisposeAsync()
    {
        GatewayClient.Dispose();
        if (_gateway is not null)
        {
            await _gateway.DisposeAsync();
        }

        if (_admin is not null)
        {
            await _admin.DisposeAsync();
        }

        if (_demo is not null)
        {
            await _demo.DisposeAsync();
        }
    }
}
