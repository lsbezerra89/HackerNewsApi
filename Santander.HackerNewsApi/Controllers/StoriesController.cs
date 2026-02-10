using Santander.HackerNewsApi.Models;
using Santander.HackerNewsApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Santander.HackerNewsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class StoriesController : ControllerBase
{
    public const int MinN = 1;
    public const int MaxN = 200;

    private readonly IHackerNewsService _hackerNewsService;

    public StoriesController(IHackerNewsService hackerNewsService)
    {
        _hackerNewsService = hackerNewsService;
    }

    /// <summary>Best n stories by score.</summary>
    [HttpGet("best")]
    [ProducesResponseType(typeof(IEnumerable<StoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<StoryResponse>>> GetBest(
        [FromQuery] int n = 10,
        CancellationToken cancellationToken = default)
    {
        if (n < MinN || n > MaxN)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid parameter",
                Detail = $"n must be between {MinN} and {MaxN}.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var stories = await _hackerNewsService.GetBestStoriesAsync(n, cancellationToken).ConfigureAwait(false);
        return Ok(stories);
    }
}
