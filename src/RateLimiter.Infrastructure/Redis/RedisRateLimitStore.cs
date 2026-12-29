using System.Globalization;
using RateLimiter.Application.Abstractions;
using RateLimiter.Domain;
using StackExchange.Redis;

namespace RateLimiter.Infrastructure.Redis;

public sealed class RedisRateLimitStore : IRateLimitStore
{
    private readonly IDatabase _database;
    private readonly LuaScript _script;

    public RedisRateLimitStore(IConnectionMultiplexer multiplexer)
    {
        _database = multiplexer.GetDatabase();
        _script = LuaScript.Prepare(LuaScriptLoader.LoadTokenBucket());
    }

    public async Task<RateLimitDecision> ConsumeAsync(
        RateLimitPolicy policy,
        ClientIdentity client,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            var key = RedisKeys.TokenBucket(policy.Id, client.Value);
            var nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var result = (RedisResult[]?)await _database.ScriptEvaluateAsync(
                _script.OriginalScript,
                [key],
                [
                    policy.Limit,
                    policy.RefillRatePerSecond.ToString(CultureInfo.InvariantCulture),
                    nowMs
                ]);

            if (result is null || result.Length < 5)
            {
                throw new InvalidOperationException("Token bucket script returned an unexpected payload.");
            }

            var allowed = (int)result[0] == 1;
            var remaining = (int)result[1];
            var retryAfterSeconds = (int)result[2];
            var resetUnixSeconds = (long)result[3];
            var limit = (int)result[4];

            return new RateLimitDecision(allowed, limit, remaining, retryAfterSeconds, resetUnixSeconds, false);
        }
        catch (RedisException exception)
        {
            throw new RateLimitUnavailableException("Redis is unavailable.", exception);
        }
        catch (TimeoutException exception)
        {
            throw new RateLimitUnavailableException("Redis is unavailable.", exception);
        }
    }
}
