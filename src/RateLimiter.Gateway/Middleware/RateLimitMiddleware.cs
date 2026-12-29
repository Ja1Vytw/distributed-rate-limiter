using RateLimiter.Application.RateLimiting;
using RateLimiter.Domain;

namespace RateLimiter.Gateway.Middleware;

public sealed class RateLimitMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, RateLimitEvaluator evaluator)
    {
        if (!ShouldLimit(context.Request.Path))
        {
            await next(context);
            return;
        }

        var apiKey = context.Request.Headers["X-Api-Key"].FirstOrDefault();
        var ipAddress = context.Connection.RemoteIpAddress?.ToString();
        var client = ClientIdentity.From(apiKey, ipAddress);
        var decision = await evaluator.EvaluateAsync(client, context.Request.Path.Value ?? "/", context.RequestAborted);

        context.Response.OnStarting(() =>
        {
            WriteRateLimitHeaders(context.Response, decision);
            return Task.CompletedTask;
        });

        if (!decision.Allowed)
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers.RetryAfter = decision.RetryAfterSeconds.ToString();
            await context.Response.WriteAsJsonAsync(new RateLimitExceededResponse(
                "rate_limit_exceeded",
                decision.RetryAfterSeconds));
            return;
        }

        await next(context);
    }

    private static bool ShouldLimit(PathString path)
    {
        return path.StartsWithSegments("/demo");
    }

    private static void WriteRateLimitHeaders(HttpResponse response, RateLimitDecision decision)
    {
        if (decision.FailOpen)
        {
            response.Headers["X-RateLimit-Fail-Open"] = "true";
        }

        if (decision.Limit <= 0)
        {
            return;
        }

        response.Headers["X-RateLimit-Limit"] = decision.Limit.ToString();
        response.Headers["X-RateLimit-Remaining"] = decision.Remaining.ToString();
        response.Headers["X-RateLimit-Reset"] = decision.ResetUnixSeconds.ToString();
    }

    private sealed record RateLimitExceededResponse(string Error, int RetryAfterSeconds);
}
