using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class OpenApiTests
{
    [Fact]
    public async Task OpenApiDocument_ReturnsValidJson()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
            });

        using var client = factory.CreateClient();

        using var response =
            await client.GetAsync("/openapi/v1.json");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(json);

        var root = document.RootElement;

        Assert.True(root.TryGetProperty("openapi", out _));
        Assert.True(root.TryGetProperty("info", out _));
        Assert.True(root.TryGetProperty("paths", out _));
    }

    [Fact]
    public async Task ScalarUi_ReturnsSuccess()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
            });

        using var client = factory.CreateClient();

        using var response =
            await client.GetAsync("/scalar/v1");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }
}