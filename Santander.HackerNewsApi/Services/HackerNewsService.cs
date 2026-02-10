using System.Globalization;
using System.Text.Json;
using Santander.HackerNewsApi.Models;
using Santander.HackerNewsApi.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Santander.HackerNewsApi.Services;

public sealed class HackerNewsService : IHackerNewsService
{
    private const string BestStoriesCacheKey = "hn:beststories:ids";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly HackerNewsOptions _options;
    private readonly SemaphoreSlim _itemFetchSemaphore;

    public HackerNewsService(
        IHttpClientFactory httpClientFactory,
        IMemoryCache cache,
        IOptions<HackerNewsOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _options = options.Value;
        _itemFetchSemaphore = new SemaphoreSlim(_options.MaxConcurrentItemRequests, _options.MaxConcurrentItemRequests);
    }

    public async Task<IReadOnlyList<StoryResponse>> GetBestStoriesAsync(int n, CancellationToken cancellationToken = default)
    {
        var ids = await GetBestStoryIdsAsync(cancellationToken).ConfigureAwait(false);
        if (ids.Count == 0)
            return Array.Empty<StoryResponse>();

        var idsToFetch = ids.Take(Math.Min(n * 3, ids.Count)).ToArray();
        var items = await GetItemsAsync(idsToFetch, cancellationToken).ConfigureAwait(false);

        return items
            .Where(i => i != null && IsValidStory(i))
            .OrderByDescending(i => i!.Score)
            .Take(n)
            .Select(i => MapToResponse(i!))
            .ToList();
    }

    private async Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken)
    {
        return await _cache.GetOrCreateAsync(BestStoriesCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(_options.BestStoriesCacheSeconds);
            return await FetchBestStoryIdsAsync(cancellationToken).ConfigureAwait(false);
        }).ConfigureAwait(false) ?? Array.Empty<int>();
    }

    private async Task<int[]> FetchBestStoryIdsAsync(CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient(HttpClientNames.HackerNews);
        var url = _options.BaseAddress.TrimEnd('/') + "/" + _options.BestStoriesPath.TrimStart('/');
        var response = await client.GetAsync(url, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var ids = JsonSerializer.Deserialize<int[]>(json);
        return ids ?? Array.Empty<int>();
    }

    private async Task<IReadOnlyList<HackerNewsItem?>> GetItemsAsync(int[] ids, CancellationToken cancellationToken)
    {
        var tasks = ids.Select(id => GetItemAsync(id, cancellationToken));
        var results = await Task.WhenAll(tasks).ConfigureAwait(false);
        return results;
    }

    private async Task<HackerNewsItem?> GetItemAsync(int id, CancellationToken cancellationToken)
    {
        var cacheKey = "hn:item:" + id;
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(_options.ItemCacheSeconds);
            return await FetchItemAsync(id, cancellationToken).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    private async Task<HackerNewsItem?> FetchItemAsync(int id, CancellationToken cancellationToken)
    {
        await _itemFetchSemaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var client = _httpClientFactory.CreateClient(HttpClientNames.HackerNews);
            var path = string.Format(_options.ItemPathTemplate, id);
            var url = _options.BaseAddress.TrimEnd('/') + "/" + path.TrimStart('/');
            var response = await client.GetAsync(url, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                return null;
            var json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return JsonSerializer.Deserialize<HackerNewsItem>(json, JsonOptions);
        }
        finally
        {
            _itemFetchSemaphore.Release();
        }
    }

    private static bool IsValidStory(HackerNewsItem item)
    {
        if (item.Deleted == true || item.Dead == true)
            return false;
        if (string.IsNullOrEmpty(item.Title))
            return false;
        return true;
    }

    private static StoryResponse MapToResponse(HackerNewsItem item)
    {
        var timeIso = item.Time > 0
            ? DateTimeOffset.FromUnixTimeSeconds(item.Time).UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)
            : string.Empty;

        return new StoryResponse
        {
            Title = item.Title ?? string.Empty,
            Uri = string.IsNullOrEmpty(item.Url) ? null : item.Url,
            PostedBy = item.By ?? string.Empty,
            Time = timeIso,
            Score = item.Score,
            CommentCount = item.Descendants
        };
    }
}

internal static class HttpClientNames
{
    public const string HackerNews = "HackerNews";
}
