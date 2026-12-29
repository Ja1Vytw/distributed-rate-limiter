using RateLimiter.Application;
using RateLimiter.Gateway.Middleware;
using RateLimiter.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiterApplication();
builder.Services.AddRateLimiterInfrastructure(builder.Configuration);
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new HealthResponse("healthy", "gateway")));
app.UseMiddleware<RateLimitMiddleware>();
app.MapReverseProxy();

app.Run();

internal sealed record HealthResponse(string Status, string Service);

public partial class Program;
