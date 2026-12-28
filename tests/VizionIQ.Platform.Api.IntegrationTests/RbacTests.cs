using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class RbacTests
{
    [Theory]
    [InlineData("PlatformAdmin", HttpStatusCode.OK)]
    [InlineData("TenantAdmin", HttpStatusCode.Forbidden)]
    [InlineData("Viewer", HttpStatusCode.Forbidden)]
    public async Task AdminEndpoint_EnforcesRole(
        string role,
        HttpStatusCode expectedStatus)
    {
        await using var factory =
            new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureTestServices(services =>
                    {
                        services
                            .AddAuthentication("Test")
                            .AddScheme<
                                AuthenticationSchemeOptions,
                                TestAuthenticationHandler>(
                                "Test",
                                _ => { });

                        services.PostConfigure<
                            AuthenticationOptions>(options =>
                        {
                            options.DefaultAuthenticateScheme = "Test";
                            options.DefaultChallengeScheme = "Test";
                            options.DefaultForbidScheme = "Test";
                        });
                    });
                });

        using var client = factory.CreateClient();

        client.DefaultRequestHeaders.Add(
            "X-Test-Role",
            role);

        using var response =
            await client.GetAsync("/api/v1/admin-status");

        Assert.Equal(expectedStatus, response.StatusCode);
    }
}