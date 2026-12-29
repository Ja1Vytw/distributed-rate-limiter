using RateLimiter.Application.Abstractions;
using StackExchange.Redis;

namespace RateLimiter.Infrastructure.Redis;

public sealed class RedisRateLimitMetrics : IRateLimitMetrics
{
    private readonly IConnectionMultiplexer _multiplexer;
    private readonly IDatabase _database;
    private long _localAllowed;
    private long _localRejected;
    private long _localFailOpen;

    public RedisRateLimitMetrics(IConnectionMultiplexer multiplexer)
    {
        _multiplexer = multiplexer;
        _database = multiplexer.GetDatabase();
    }

    public void RecordAllowed(string clientId, string route)
    {
        Increment(RedisKeys.MetricsAllowed, ref _localAllowed);
    }

    public void RecordRejected(string clientId, string route)
    {
        Increment(RedisKeys.MetricsRejected, ref _localRejected);
    }

    public void RecordFailOpen(string clientId, string route)
    {
        Increment(RedisKeys.MetricsFailOpen, ref _localFailOpen);
    }

    public RateLimitMetricsSnapshot Snapshot()
    {
        var redisAvailable = IsRedisAvailable();
        return new RateLimitMetricsSnapshot(
            ReadCounter(RedisKeys.MetricsAllowed, _localAllowed),
            ReadCounter(RedisKeys.MetricsRejected, _localRejected),
            ReadCounter(RedisKeys.MetricsFailOpen, _localFailOpen),
            redisAvailable);
    }

    private void Increment(string key, ref long localCounter)
    {
        if (!_multiplexer.IsConnected)
        {
            Interlocked.Increment(ref localCounter);
            return;
        }

        try
        {
            _database.StringIncrement(key);
        }
        catch (RedisException)
        {
            Interlocked.Increment(ref localCounter);
        }
        catch (TimeoutException)
        {
            Interlocked.Increment(ref localCounter);
        }
    }

    private bool IsRedisAvailable()
    {
        if (!_multiplexer.IsConnected)
        {
            return false;
        }

        try
        {
            _database.Ping();
            return true;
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

    private long ReadCounter(string key, long localCounter)
    {
        if (!_multiplexer.IsConnected)
        {
            return Interlocked.Read(ref localCounter);
        }

        try
        {
            var value = _database.StringGet(key);
            var redisValue = value.HasValue && long.TryParse(value.ToString(), out var parsed) ? parsed : 0;
            return redisValue + Interlocked.Read(ref localCounter);
        }
        catch (RedisException)
        {
            return Interlocked.Read(ref localCounter);
        }
        catch (RedisTimeoutException)
        {
            return Interlocked.Read(ref localCounter);
        }
    }
}
