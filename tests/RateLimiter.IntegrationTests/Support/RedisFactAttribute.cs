namespace RateLimiter.IntegrationTests.Support;

public sealed class RedisFactAttribute : FactAttribute
{
    public RedisFactAttribute()
    {
        if (!RedisProbe.IsAvailable())
        {
            Skip = "Redis is not available on localhost:6379.";
        }
    }
}
