using Santander.HackerNewsApi.Options;
using Santander.HackerNewsApi.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace Santander.HackerNewsApi.Health;

/// <summary>Checks HN API is reachable.</summary>
public sealed class HackerNewsHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly HackerNewsOptions _options;

    public HackerNewsHealthCheck(IHttpClientFactory httpClientFactory, IOptions<HackerNewsOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = _httpClientFactory.CreateClient(HttpClientNames.HackerNews);
            var url = _options.BaseAddress.TrimEnd('/') + "/" + _options.BestStoriesPath.TrimStart('/');
            var response = await client.GetAsync(url, cancellationToken).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
                return HealthCheckResult.Healthy("Hacker News API is reachable.");

            return HealthCheckResult.Degraded(
                $"Hacker News API returned {response.StatusCode}.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "Hacker News API is unreachable.",
                exception: ex);
        }
    }
}
