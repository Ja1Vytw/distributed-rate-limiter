using System.Text.Json.Serialization;
using RateLimiter.Admin.Api.Contracts;
using RateLimiter.Application;
using RateLimiter.Application.Abstractions;
using RateLimiter.Application.Policies;
using RateLimiter.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddOpenApi();
builder.Services.AddRateLimiterApplication();
builder.Services.AddRateLimiterInfrastructure(builder.Configuration);

var app = builder.Build();

app.MapOpenApi();

app.MapGet("/health", (IRateLimitMetrics metrics) =>
{
    var snapshot = metrics.Snapshot();
    var status = snapshot.RedisAvailable ? "healthy" : "degraded";
    return Results.Ok(new HealthResponse(status, "admin-api", snapshot.RedisAvailable));
});

app.MapGet("/api/policies", async (PolicyService policies, CancellationToken cancellationToken) =>
{
    try
    {
        var items = await policies.ListAsync(cancellationToken);
        return Results.Ok(items.Select(PolicyResponse.From));
    }
    catch (RateLimitUnavailableException)
    {
        return Results.Json(new ErrorResponse("redis_unavailable"), statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.MapPut("/api/policies/{id}", async (
    string id,
    UpdatePolicyRequest request,
    PolicyService policies,
    CancellationToken cancellationToken) =>
{
    try
    {
        var updated = await policies.UpdateAsync(
            id,
            request.ClientId,
            request.RoutePattern,
            request.Algorithm,
            request.Limit,
            request.WindowSeconds,
            cancellationToken);
        return Results.Ok(PolicyResponse.From(updated));
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound(new ErrorResponse("policy_not_found"));
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new ErrorResponse(exception.Message));
    }
    catch (RateLimitUnavailableException)
    {
        return Results.Json(new ErrorResponse("redis_unavailable"), statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.MapGet("/api/metrics/summary", (IRateLimitMetrics metrics) =>
{
    return Results.Ok(MetricsSummaryResponse.From(metrics.Snapshot()));
});

app.Run();

internal sealed record HealthResponse(string Status, string Service, bool RedisAvailable);

internal sealed record ErrorResponse(string Error);

public partial class Program;
