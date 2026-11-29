using Microsoft.Extensions.DependencyInjection;
using ZeroAlloc.Resilience;

var services = new ServiceCollection();
services.AddWeatherClientResilience<FlakyWeatherClient>();

using var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<IWeatherClient>();
Console.WriteLine(await client.GetForecastAsync("Amsterdam", CancellationToken.None));

[Retry(MaxAttempts = 3, BackoffMs = 100, Jitter = true)]
//[Timeout(Ms = 5_000)]
//[RateLimit(MaxPerSecond = 100, BurstSize = 10)]
//[CircuitBreaker(MaxFailures = 5, ResetMs = 30_000)]
public interface IWeatherClient
{
    ValueTask<string> GetForecastAsync(string city, CancellationToken ct);
}

public sealed class FlakyWeatherClient : IWeatherClient
{
    private int _calls;

    public ValueTask<string> GetForecastAsync(string city, CancellationToken ct)
        => ++_calls < 2
            ? throw new HttpRequestException($"attempt {_calls} failed")
            : ValueTask.FromResult($"{city}: sunny, after {_calls} attempts");
}
