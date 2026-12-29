using System.Text.Json;
using RateLimiter.Application.Abstractions;
using RateLimiter.Domain;
using StackExchange.Redis;

namespace RateLimiter.Infrastructure.Redis;

public sealed class RedisRateLimitPolicyStore : IRateLimitPolicyStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private readonly IDatabase _database;
    private readonly SemaphoreSlim _seedLock = new(1, 1);

    public RedisRateLimitPolicyStore(IConnectionMultiplexer multiplexer)
    {
        _database = multiplexer.GetDatabase();
    }

    public Task<IReadOnlyList<RateLimitPolicy>> ListAsync(CancellationToken cancellationToken)
    {
        return ExecuteAsync(async () =>
        {
            await EnsureSeededAsync(cancellationToken);
            var entries = await _database.HashGetAllAsync(RedisKeys.Policies);
            IReadOnlyList<RateLimitPolicy> policies = entries
                .Select(entry => Deserialize(entry.Value))
                .OrderBy(policy => policy.Id, StringComparer.Ordinal)
                .ToArray();
            return policies;
        });
    }

    public Task<RateLimitPolicy?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        return ExecuteAsync(async () =>
        {
            await EnsureSeededAsync(cancellationToken);
            var value = await _database.HashGetAsync(RedisKeys.Policies, id);
            return value.HasValue ? Deserialize(value) : null;
        });
    }

    public async Task<RateLimitPolicy?> ResolveAsync(string clientId, string route, CancellationToken cancellationToken)
    {
        var policies = await ListAsync(cancellationToken);
        var matches = policies.Where(policy => policy.Matches(clientId, route)).ToArray();
        return matches.FirstOrDefault(policy => policy.ClientId != "*") ?? matches.FirstOrDefault();
    }

    public Task UpsertAsync(RateLimitPolicy policy, CancellationToken cancellationToken)
    {
        return ExecuteAsync(async () =>
        {
            await EnsureSeededAsync(cancellationToken);
            var payload = JsonSerializer.Serialize(PolicyDocument.From(policy), SerializerOptions);
            await _database.HashSetAsync(RedisKeys.Policies, policy.Id, payload);
        });
    }

    private static async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return await action();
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

    private static async Task ExecuteAsync(Func<Task> action)
    {
        try
        {
            await action();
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

    private async Task EnsureSeededAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (await _database.HashLengthAsync(RedisKeys.Policies) > 0)
        {
            return;
        }

        await _seedLock.WaitAsync(cancellationToken);
        try
        {
            if (await _database.HashLengthAsync(RedisKeys.Policies) > 0)
            {
                return;
            }

            var seed = new RateLimitPolicy(
                "demo-default",
                "demo",
                "/demo/*",
                RateLimitAlgorithm.TokenBucket,
                10,
                10);
            var payload = JsonSerializer.Serialize(PolicyDocument.From(seed), SerializerOptions);
            await _database.HashSetAsync(RedisKeys.Policies, seed.Id, payload);
        }
        finally
        {
            _seedLock.Release();
        }
    }

    private static RateLimitPolicy Deserialize(RedisValue value)
    {
        var document = JsonSerializer.Deserialize<PolicyDocument>(value.ToString(), SerializerOptions)
            ?? throw new InvalidOperationException("Policy payload is invalid.");
        return document.ToPolicy();
    }
}
