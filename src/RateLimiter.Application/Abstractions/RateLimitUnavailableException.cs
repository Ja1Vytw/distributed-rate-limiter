namespace RateLimiter.Application.Abstractions;

public sealed class RateLimitUnavailableException : Exception
{
    public RateLimitUnavailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
