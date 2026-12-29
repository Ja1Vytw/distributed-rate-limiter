var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();

app.MapGet("/health", () => Results.Ok(new HealthResponse("healthy", "demo-backend")));

app.MapGet("/demo/ping", () => Results.Ok(new PingResponse("pong", DateTimeOffset.UtcNow)));

app.MapGet("/demo/orders", () => Results.Ok(DemoOrders.All));

app.Run();

internal sealed record HealthResponse(string Status, string Service);

internal sealed record PingResponse(string Message, DateTimeOffset Timestamp);

internal sealed record DemoOrder(string Id, string Customer, decimal Amount);

internal static class DemoOrders
{
    public static readonly DemoOrder[] All =
    [
        new("ord-1001", "demo", 120.50m),
        new("ord-1002", "demo", 89.90m),
        new("ord-1003", "acme", 42.00m)
    ];
}

public partial class Program;
