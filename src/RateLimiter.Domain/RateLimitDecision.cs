namespace RateLimiter.Domain;

public sealed record RateLimitDecision(
    bool Allowed,
    int Limit,
    int Remaining,
    int RetryAfterSeconds,
    long ResetUnixSeconds,
    bool FailOpen);
