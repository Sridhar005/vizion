using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class ApiVersioningTests
{
    [Fact]
    public async Task StatusEndpoint_ReturnsVersionV1()
    {
        await using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        using var response =
            await client.GetAsync("/api/v1/status");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<PlatformStatusResponse>();

        Assert.NotNull(result);
        Assert.Equal("VizionIQ.Platform.Api", result.Service);
        Assert.Equal("v1", result.Version);
        Assert.Equal("Running", result.Status);
    }

    private sealed record PlatformStatusResponse(
        string Service,
        string Version,
        string Status,
        DateTimeOffset Timestamp);
}
