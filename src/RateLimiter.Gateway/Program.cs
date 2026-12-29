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
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders(
                "X-RateLimit-Limit",
                "X-RateLimit-Remaining",
                "X-RateLimit-Reset",
                "X-RateLimit-Fail-Open",
                "Retry-After"));
});

var app = builder.Build();

app.UseCors();
app.UseHttpMetrics();
app.MapGet("/health", (IRateLimitMetrics metrics) =>
{
    var snapshot = metrics.Snapshot();
    var status = snapshot.RedisAvailable ? "healthy" : "degraded";
    return Results.Ok(new HealthResponse(status, "gateway", snapshot.RedisAvailable));
});
app.MapMetrics();
app.MapGet("/api/metrics/summary", (IRateLimitMetrics metrics) =>
{
    var snapshot = metrics.Snapshot();
    return Results.Ok(new MetricsSummaryResponse(
        snapshot.Allowed,
        snapshot.Rejected,
        snapshot.FailOpen,
        snapshot.RedisAvailable));
});
app.UseMiddleware<RateLimitMiddleware>();
app.MapReverseProxy();

app.Run();

internal sealed record HealthResponse(string Status, string Service, bool RedisAvailable);

internal sealed record MetricsSummaryResponse(
    long Allowed,
    long Rejected,
    long FailOpen,
    bool RedisAvailable);

public partial class Program;
