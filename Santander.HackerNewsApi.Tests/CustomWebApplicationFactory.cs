using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Santander.HackerNewsApi.Tests;

/// <summary>Web app factory for integration tests.</summary>
public sealed class CustomWebApplicationFactory : WebApplicationFactory<global::Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        var apiProjectDir = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Santander.HackerNewsApi"));
        if (Directory.Exists(apiProjectDir))
            builder.UseContentRoot(apiProjectDir);
    }
}
