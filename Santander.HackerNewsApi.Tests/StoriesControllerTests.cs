using System.Net;
using System.Net.Http.Json;
using Santander.HackerNewsApi.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Santander.HackerNewsApi.Tests;

[Collection("WebApplication")]
public class StoriesControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public StoriesControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(201)]
    [InlineData(500)]
    public async Task GetBest_InvalidN_Returns400(int n)
    {
        var response = await _client.GetAsync($"/api/stories/best?n={n}").ConfigureAwait(false);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(20)]
    public async Task GetBest_ValidN_Returns200(int n)
    {
        var response = await _client.GetAsync($"/api/stories/best?n={n}").ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var stories = await response.Content.ReadFromJsonAsync<StoryResponse[]>().ConfigureAwait(false);
        Assert.NotNull(stories);
        Assert.True(stories.Length <= n, "Should return at most n stories");
    }

    [Fact]
    public async Task GetBest_DefaultN_Returns10()
    {
        var response = await _client.GetAsync("/api/stories/best").ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var stories = await response.Content.ReadFromJsonAsync<StoryResponse[]>().ConfigureAwait(false);
        Assert.NotNull(stories);
        Assert.True(stories.Length <= 10);
    }

    [Fact]
    public async Task GetBest_Response_HasExpectedShape()
    {
        var response = await _client.GetAsync("/api/stories/best?n=1").ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var stories = await response.Content.ReadFromJsonAsync<StoryResponse[]>().ConfigureAwait(false);
        Assert.NotNull(stories);
        if (stories.Length > 0)
        {
            var first = stories[0];
            Assert.NotNull(first.Title);
            Assert.NotNull(first.PostedBy);
            Assert.NotNull(first.Time);
            Assert.True(first.Score >= 0);
            Assert.True(first.CommentCount >= 0);
        }
    }
}
