namespace RateLimiter.Domain;

public sealed class RateLimitPolicy
{
    public RateLimitPolicy(
        string id,
        string clientId,
        string routePattern,
        RateLimitAlgorithm algorithm,
        int limit,
        int windowSeconds)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Policy id is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(clientId))
        {
            throw new ArgumentException("Client id is required.", nameof(clientId));
        }

        if (string.IsNullOrWhiteSpace(routePattern))
        {
            throw new ArgumentException("Route pattern is required.", nameof(routePattern));
        }

        if (limit <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(limit), "Limit must be greater than zero.");
        }

        if (windowSeconds <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(windowSeconds), "Window must be greater than zero.");
        }

        Id = id.Trim();
        ClientId = clientId.Trim();
        RoutePattern = routePattern.Trim();
        Algorithm = algorithm;
        Limit = limit;
        WindowSeconds = windowSeconds;
    }

    public string Id { get; }

    public string ClientId { get; }

    public string RoutePattern { get; }

    public RateLimitAlgorithm Algorithm { get; }

    public int Limit { get; }

    public int WindowSeconds { get; }

    public double RefillRatePerSecond => (double)Limit / WindowSeconds;

    public bool Matches(string clientId, string route)
    {
        var clientMatches = ClientId == "*" || string.Equals(ClientId, clientId, StringComparison.OrdinalIgnoreCase);
        return clientMatches && RouteMatches(route);
    }

    private bool RouteMatches(string route)
    {
        if (RoutePattern.EndsWith("/*", StringComparison.Ordinal))
        {
            var prefix = RoutePattern[..^1];
            return route.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
        }

        return string.Equals(RoutePattern, route, StringComparison.OrdinalIgnoreCase);
    }
}
