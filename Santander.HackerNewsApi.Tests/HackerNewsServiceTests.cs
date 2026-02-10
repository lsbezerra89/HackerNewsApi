using System.Net;
using System.Text.Json;
using Santander.HackerNewsApi.Models;
using Santander.HackerNewsApi.Options;
using Santander.HackerNewsApi.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using Xunit;

namespace Santander.HackerNewsApi.Tests;

public class HackerNewsServiceTests
{
    private static IHttpClientFactory CreateMockHttpClientFactory(
        int[]? bestStoryIds = null,
        HackerNewsItem? item = null)
    {
        bestStoryIds ??= [123, 456];
        var idsJson = JsonSerializer.Serialize(bestStoryIds);
        var itemJson = item != null ? JsonSerializer.Serialize(item) : "{}";

        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(m =>
                    m.RequestUri != null && m.RequestUri.AbsoluteUri.Contains("beststories")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(idsJson) });

        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(m =>
                    m.RequestUri != null && m.RequestUri.AbsoluteUri.Contains("item/")),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(itemJson) });

        var client = new HttpClient(handler.Object) { BaseAddress = new Uri("https://hacker-news.firebaseio.com/v0/") };
        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(client);
        return factory.Object;
    }

    [Fact]
    public async Task GetBestStoriesAsync_EmptyIds_ReturnsEmpty()
    {
        var factory = CreateMockHttpClientFactory([]);
        var cache = new MemoryCache(new MemoryCacheOptions());
        var options = Microsoft.Extensions.Options.Options.Create(new HackerNewsOptions());
        var service = new HackerNewsService(factory, cache, options);

        var result = await service.GetBestStoriesAsync(5).ConfigureAwait(false);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetBestStoriesAsync_ValidIds_ReturnsMappedStories()
    {
        var item = new HackerNewsItem
        {
            Id = 123,
            Title = "Test Story",
            Url = "https://example.com",
            By = "user1",
            Time = 1570887781,
            Score = 100,
            Descendants = 50
        };
        var factory = CreateMockHttpClientFactory([123], item);
        var cache = new MemoryCache(new MemoryCacheOptions());
        var options = Microsoft.Extensions.Options.Options.Create(new HackerNewsOptions());
        var service = new HackerNewsService(factory, cache, options);

        var result = await service.GetBestStoriesAsync(1).ConfigureAwait(false);

        Assert.Single(result);
        Assert.Equal("Test Story", result[0].Title);
        Assert.Equal("https://example.com", result[0].Uri);
        Assert.Equal("user1", result[0].PostedBy);
        Assert.Equal(100, result[0].Score);
        Assert.Equal(50, result[0].CommentCount);
        Assert.Contains("2019", result[0].Time);
    }

    [Fact]
    public async Task GetBestStoriesAsync_NullUrl_ReturnsNullUri()
    {
        var item = new HackerNewsItem
        {
            Id = 456,
            Title = "Ask HN",
            Url = null,
            By = "user2",
            Time = 1570887781,
            Score = 10,
            Descendants = 5
        };
        var factory = CreateMockHttpClientFactory([456], item);
        var cache = new MemoryCache(new MemoryCacheOptions());
        var options = Microsoft.Extensions.Options.Options.Create(new HackerNewsOptions());
        var service = new HackerNewsService(factory, cache, options);

        var result = await service.GetBestStoriesAsync(1).ConfigureAwait(false);

        Assert.Single(result);
        Assert.Null(result[0].Uri);
    }
}
