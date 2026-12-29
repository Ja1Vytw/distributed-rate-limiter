using RateLimiter.Application.Abstractions;
using StackExchange.Redis;

namespace RateLimiter.Infrastructure.Redis;

public sealed class RedisRateLimitMetrics : IRateLimitMetrics
{
    private readonly IConnectionMultiplexer _multiplexer;
    private readonly IDatabase _database;

    public RedisRateLimitMetrics(IConnectionMultiplexer multiplexer)
    {
        _multiplexer = multiplexer;
        _database = multiplexer.GetDatabase();
    }

    public void RecordAllowed(string clientId, string route)
    {
        _database.StringIncrement(RedisKeys.MetricsAllowed, flags: CommandFlags.FireAndForget);
    }

    public void RecordRejected(string clientId, string route)
    {
        _database.StringIncrement(RedisKeys.MetricsRejected, flags: CommandFlags.FireAndForget);
    }

    public void RecordFailOpen(string clientId, string route)
    {
        _database.StringIncrement(RedisKeys.MetricsFailOpen, flags: CommandFlags.FireAndForget);
    }

    public RateLimitMetricsSnapshot Snapshot()
    {
        var redisAvailable = IsRedisAvailable();
        return new RateLimitMetricsSnapshot(
            ReadCounter(RedisKeys.MetricsAllowed),
            ReadCounter(RedisKeys.MetricsRejected),
            ReadCounter(RedisKeys.MetricsFailOpen),
            redisAvailable);
    }

    private bool IsRedisAvailable()
    {
        try
        {
            _database.Ping();
            return _multiplexer.IsConnected;
        }
        catch (RedisException)
        {
            return false;
        }
        catch (RedisTimeoutException)
        {
            return false;
        }
    }

    private long ReadCounter(string key)
    {
        try
        {
            var value = _database.StringGet(key);
            return value.HasValue && long.TryParse(value.ToString(), out var parsed) ? parsed : 0;
        }
        catch (RedisException)
        {
            return 0;
        }
        catch (RedisTimeoutException)
        {
            return 0;
        }
    }
}
