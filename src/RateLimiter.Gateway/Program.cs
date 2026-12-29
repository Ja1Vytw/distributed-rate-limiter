using Prometheus;
using RateLimiter.Application;
using RateLimiter.Application.Abstractions;
using RateLimiter.Gateway.Metrics;
using RateLimiter.Gateway.Middleware;
using RateLimiter.Infrastructure;
using RateLimiter.Infrastructure.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiterApplication();
builder.Services.AddRateLimiterInfrastructure(builder.Configuration);
builder.Services.AddSingleton<RedisRateLimitMetrics>();
builder.Services.AddSingleton<IRateLimitMetrics>(provider =>
    new PrometheusRateLimitMetrics(provider.GetRequiredService<RedisRateLimitMetrics>()));
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseHttpMetrics();
app.MapGet("/health", (IRateLimitMetrics metrics) =>
{
    var snapshot = metrics.Snapshot();
    var status = snapshot.RedisAvailable ? "healthy" : "degraded";
    return Results.Ok(new HealthResponse(status, "gateway", snapshot.RedisAvailable));
});
app.MapMetrics();
app.UseMiddleware<RateLimitMiddleware>();
app.MapReverseProxy();

app.Run();

internal sealed record HealthResponse(string Status, string Service, bool RedisAvailable);

public partial class Program;
