using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Web.Tests;

public sealed class CarWebFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"car-test-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Car", $"Data Source={_dbPath}");
        builder.UseSetting("Access:SeedPassword", AccessEndpointsTests.Password);
        builder.UseSetting("Access:PasswordIterations", "1000");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }
}

/// <summary>Hard gate G1: no anonymous access to any /api route, now and for every future route.</summary>
public partial class EndpointSecurityTests(CarWebFactory factory) : IClassFixture<CarWebFactory>
{
    [GeneratedRegex(@"\{[^}]+\}")]
    private static partial Regex RouteParameter();

    [Fact]
    public async Task Every_api_route_returns_401_without_a_session()
    {
        var routes = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(e => e.RoutePattern.RawText!.TrimStart('/').StartsWith("api/", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.NotEmpty(routes);

        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        foreach (var route in routes)
        {
            var path = RouteParameter().Replace(route.RoutePattern.RawText!, _ => Guid.NewGuid().ToString());

            foreach (var verb in route.Metadata.OfType<HttpMethodMetadata>().SelectMany(m => m.HttpMethods))
            {
                var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(verb), path));

                Assert.True(
                    response.StatusCode == HttpStatusCode.Unauthorized,
                    $"{verb} {path} returned {(int)response.StatusCode} without a session");
            }
        }
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/health/ready")]
    public async Task Health_endpoints_are_open(string path)
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Responses_carry_security_headers()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
    }
}
