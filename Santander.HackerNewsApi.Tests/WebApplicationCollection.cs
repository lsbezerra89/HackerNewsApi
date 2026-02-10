using Xunit;

namespace Santander.HackerNewsApi.Tests;

[CollectionDefinition("WebApplication")]
public sealed class WebApplicationCollection : ICollectionFixture<CustomWebApplicationFactory>
{
}
