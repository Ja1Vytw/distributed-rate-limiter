using RateLimiter.Application.Abstractions;
using RateLimiter.Domain;

namespace RateLimiter.Application.RateLimiting;

public sealed class RateLimitEvaluator(
    IRateLimitPolicyStore policyStore,
    IEnumerable<IRateLimitAlgorithm> algorithms,
    IRateLimitMetrics metrics)
{
    public async Task<RateLimitDecision> EvaluateAsync(
        ClientIdentity client,
        string route,
        CancellationToken cancellationToken)
    {
        try
        {
            var policy = await policyStore.ResolveAsync(client.Value, route, cancellationToken);
            if (policy is null)
            {
                return new RateLimitDecision(true, 0, 0, 0, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), false);
            }

            var algorithm = algorithms.FirstOrDefault(item => item.Algorithm == policy.Algorithm)
                ?? throw new InvalidOperationException($"Algorithm {policy.Algorithm} is not registered.");

            var decision = await algorithm.EvaluateAsync(policy, client, cancellationToken);
            if (decision.FailOpen)
            {
                metrics.RecordFailOpen(client.Value, route);
            }
            else if (decision.Allowed)
            {
                metrics.RecordAllowed(client.Value, route);
            }
            else
            {
                metrics.RecordRejected(client.Value, route);
            }

            return decision;
        }
        catch (RateLimitUnavailableException)
        {
            metrics.RecordFailOpen(client.Value, route);
            return new RateLimitDecision(true, 0, 0, 0, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), true);
        }
    }
}
