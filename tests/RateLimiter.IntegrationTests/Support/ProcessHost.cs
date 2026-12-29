using System.Diagnostics;

namespace RateLimiter.IntegrationTests.Support;

internal sealed class ProcessHost : IAsyncDisposable
{
    private readonly Process _process;

    private ProcessHost(Process process, string address)
    {
        _process = process;
        Address = address;
    }

    public string Address { get; }

    public static async Task<ProcessHost> StartAsync(
        string assemblyFileName,
        string projectDirectoryName,
        string address,
        IReadOnlyDictionary<string, string>? environment = null)
    {
        var assemblyPath = Path.Combine(AppContext.BaseDirectory, assemblyFileName);
        var contentRoot = Path.Combine(RepoRoot.Find(), "src", projectDirectoryName);
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"exec \"{assemblyPath}\" --urls {address}",
            WorkingDirectory = contentRoot,
            UseShellExecute = false,
        };

        startInfo.Environment["ASPNETCORE_CONTENTROOT"] = contentRoot;

        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        if (environment is not null)
        {
            foreach (var pair in environment)
            {
                startInfo.Environment[pair.Key] = pair.Value;
            }
        }

        var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Failed to start {assemblyFileName}.");

        var host = new ProcessHost(process, address);
        await host.WaitUntilHealthyAsync();
        return host;
    }

    public async ValueTask DisposeAsync()
    {
        if (!_process.HasExited)
        {
            _process.Kill(entireProcessTree: true);
            await _process.WaitForExitAsync();
        }

        _process.Dispose();
    }

    private async Task WaitUntilHealthyAsync()
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        var deadline = DateTime.UtcNow.AddSeconds(20);

        while (DateTime.UtcNow < deadline)
        {
            if (_process.HasExited)
            {
                throw new InvalidOperationException($"Host {Address} exited during startup.");
            }

            try
            {
                var response = await client.GetAsync($"{Address}/health");
                if (response.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch (HttpRequestException)
            {
            }
            catch (TaskCanceledException)
            {
            }

            await Task.Delay(200);
        }

        throw new TimeoutException($"Host {Address} did not become healthy.");
    }
}
