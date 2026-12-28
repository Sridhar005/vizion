using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc.Testing;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class AuthenticationTests
{
    [Fact]
    public async Task PublicEndpoint_AllowsAnonymousAccess()
    {
        await using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        using var response =
            await client.GetAsync("/api/v1/status");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        using var response =
            await client.GetAsync("/api/v1/secure-status");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithInvalidToken_ReturnsUnauthorized()
    {
        await using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                "invalid.jwt.token");

        using var response =
            await client.GetAsync("/api/v1/secure-status");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }
}