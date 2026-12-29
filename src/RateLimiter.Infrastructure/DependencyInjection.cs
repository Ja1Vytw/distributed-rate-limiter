using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RateLimiter.Application.Abstractions;
using RateLimiter.Infrastructure.Redis;
using StackExchange.Redis;

namespace RateLimiter.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddRateLimiterInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
        services.AddSingleton<IConnectionMultiplexer>(provider =>
        {
            var options = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<RedisOptions>>().Value;
            var configurationOptions = ConfigurationOptions.Parse(options.ConnectionString);
            configurationOptions.AbortOnConnectFail = false;
            return ConnectionMultiplexer.Connect(configurationOptions);
        });
        services.AddSingleton<IRateLimitStore, RedisRateLimitStore>();
        services.AddSingleton<IRateLimitPolicyStore, RedisRateLimitPolicyStore>();
        services.AddSingleton<IRateLimitMetrics, RedisRateLimitMetrics>();
        return services;
    }
}
