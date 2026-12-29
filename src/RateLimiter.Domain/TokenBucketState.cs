namespace RateLimiter.Domain;

public sealed record TokenBucketState(double Tokens, DateTimeOffset LastRefillUtc);
