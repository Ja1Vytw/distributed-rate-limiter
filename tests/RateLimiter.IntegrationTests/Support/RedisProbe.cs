using StackExchange.Redis;

namespace RateLimiter.IntegrationTests.Support;

internal static class RedisProbe
{
    public static bool IsAvailable()
    {
        try
        {
            var options = ConfigurationOptions.Parse("localhost:6379");
            options.AbortOnConnectFail = true;
            options.ConnectTimeout = 500;
            options.SyncTimeout = 500;
            using var multiplexer = ConnectionMultiplexer.Connect(options);
            return multiplexer.IsConnected;
        }
        catch (RedisException)
        {
            return false;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }
}
