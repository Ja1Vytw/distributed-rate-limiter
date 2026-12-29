namespace RateLimiter.Domain;

public sealed record TokenBucketResult(RateLimitDecision Decision, TokenBucketState State);
