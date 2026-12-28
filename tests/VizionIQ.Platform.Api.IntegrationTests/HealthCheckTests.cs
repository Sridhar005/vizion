using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class HealthCheckTests
{
    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task HealthEndpoint_ReturnsHealthy(string endpoint)
    {
        await using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        using var response = await client.GetAsync(endpoint);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal("Healthy", content);
    }
}