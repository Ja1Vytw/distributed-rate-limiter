namespace RateLimiter.Domain;

public sealed record ClientIdentity(string Value)
{
    public static ClientIdentity From(string? apiKey, string? ipAddress)
    {
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            return new ClientIdentity(apiKey.Trim());
        }

        if (!string.IsNullOrWhiteSpace(ipAddress))
        {
            return new ClientIdentity(ipAddress.Trim());
        }

        return new ClientIdentity("anonymous");
    }
}
