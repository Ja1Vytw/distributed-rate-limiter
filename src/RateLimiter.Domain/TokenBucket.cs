namespace RateLimiter.Domain;

public static class TokenBucket
{
    public static TokenBucketState CreateFull(RateLimitPolicy policy, DateTimeOffset nowUtc)
    {
        return new TokenBucketState(policy.Limit, nowUtc);
    }

    public static TokenBucketResult Consume(
        RateLimitPolicy policy,
        TokenBucketState state,
        DateTimeOffset nowUtc)
    {
        var elapsedSeconds = Math.Max(0, (nowUtc - state.LastRefillUtc).TotalSeconds);
        var tokens = Math.Min(policy.Limit, state.Tokens + (elapsedSeconds * policy.RefillRatePerSecond));

        if (tokens >= 1)
        {
            var remainingTokens = tokens - 1;
            var nextState = new TokenBucketState(remainingTokens, nowUtc);
            var decision = new RateLimitDecision(
                true,
                policy.Limit,
                (int)Math.Floor(remainingTokens),
                0,
                CalculateResetUnixSeconds(policy, remainingTokens, nowUtc),
                false);

            return new TokenBucketResult(decision, nextState);
        }

        var retryAfterSeconds = Math.Max(1, (int)Math.Ceiling((1 - tokens) / policy.RefillRatePerSecond));
        var deniedState = new TokenBucketState(tokens, nowUtc);
        var denied = new RateLimitDecision(
            false,
            policy.Limit,
            0,
            retryAfterSeconds,
            CalculateResetUnixSeconds(policy, tokens, nowUtc),
            false);

        return new TokenBucketResult(denied, deniedState);
    }

    private static long CalculateResetUnixSeconds(
        RateLimitPolicy policy,
        double tokens,
        DateTimeOffset nowUtc)
    {
        var missingTokens = Math.Max(0, policy.Limit - tokens);
        var secondsToFull = missingTokens / policy.RefillRatePerSecond;
        return nowUtc.AddSeconds(secondsToFull).ToUnixTimeSeconds();
    }
}
