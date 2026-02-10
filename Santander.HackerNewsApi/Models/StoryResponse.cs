namespace Santander.HackerNewsApi.Models;

/// <summary>Best story response.</summary>
public sealed class StoryResponse
{
    public string Title { get; init; } = string.Empty;
    public string? Uri { get; init; }
    public string PostedBy { get; init; } = string.Empty;
    public string Time { get; init; } = string.Empty; 
    public int Score { get; init; }
    public int CommentCount { get; init; }
}
