using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace EventExamProject.UnitTests;

public class MetricsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public MetricsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:DefaultConnection",
                "Host=localhost;Port=5455;Database=users;Username=test;Password=test");
            builder.UseSetting("Jwt:Secret", "test_jwt_secret_key_that_is_at_least_32_bytes_long");
            builder.UseSetting("Otlp:Endpoint", "http://localhost:4317");
        });
    }

    [Fact]
    public async Task GetMetrics_ReturnsPrometheusMetricsWithHttpRequestDuration()
    {
        using var client = _factory.CreateClient();

        // Trigger a regular HTTP request so Hosting metrics emit request duration samples
        await client.GetAsync("/swagger/v1/swagger.json");

        var response = await client.GetAsync("/metrics");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("http_server_request_duration_seconds_count", body);
        Assert.Contains("http_server_active_requests", body);
    }
}
