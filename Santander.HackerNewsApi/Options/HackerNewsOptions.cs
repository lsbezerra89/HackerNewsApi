using System.ComponentModel.DataAnnotations;

namespace Santander.HackerNewsApi.Options;

public sealed class HackerNewsOptions
{
    public const string SectionName = "HackerNews";

    [Required]
    [Url]
    public string BaseAddress { get; set; } = "https://hacker-news.firebaseio.com/v0/";

    [Required]
    [MinLength(1)]
    public string BestStoriesPath { get; set; } = "beststories.json";

    [Required]
    [MinLength(1)]
    public string ItemPathTemplate { get; set; } = "item/{0}.json";

    [Range(1, 3600)]
    public int BestStoriesCacheSeconds { get; set; } = 60;

    [Range(1, 86400)]
    public int ItemCacheSeconds { get; set; } = 300;

    [Range(1, 100)]
    public int MaxConcurrentItemRequests { get; set; } = 20;

    [Range(1, 120)]
    public int TimeoutSeconds { get; set; } = 10;
}
