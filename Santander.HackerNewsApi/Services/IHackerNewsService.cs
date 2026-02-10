namespace Santander.HackerNewsApi.Services;

public interface IHackerNewsService
{
    Task<IReadOnlyList<Models.StoryResponse>> GetBestStoriesAsync(int n, CancellationToken cancellationToken = default);
}
