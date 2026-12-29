using System.Reflection;

namespace RateLimiter.Infrastructure.Redis;

internal static class LuaScriptLoader
{
    public static string LoadTokenBucket()
    {
        var assembly = typeof(LuaScriptLoader).Assembly;
        const string resourceName = "RateLimiter.Infrastructure.Redis.token-bucket.lua";
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' was not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
