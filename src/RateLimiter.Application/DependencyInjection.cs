using Microsoft.Extensions.DependencyInjection;
using RateLimiter.Application.Abstractions;
using RateLimiter.Application.Policies;
using RateLimiter.Application.RateLimiting;

namespace RateLimiter.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddRateLimiterApplication(this IServiceCollection services)
    {
        services.AddSingleton<IRateLimitAlgorithm, TokenBucketRateLimitAlgorithm>();
        services.AddSingleton<RateLimitEvaluator>();
        services.AddSingleton<PolicyService>();
        return services;
    }
}
