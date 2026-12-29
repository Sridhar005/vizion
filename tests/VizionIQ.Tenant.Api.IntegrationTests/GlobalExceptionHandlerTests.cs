using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class GlobalExceptionHandlerTests
{
    [Fact]
    public async Task UnhandledException_ReturnsProblemDetails()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.Configure<RouteOptions>(_ => { });

                    services.AddSingleton<
                        IStartupFilter,
                        TestExceptionEndpointStartupFilter>();
                });
            });

        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        using var response =
            await client.GetAsync("/test-exception");

        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        var json = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(json);

        var root = document.RootElement;

        Assert.Equal(
            500,
            root.GetProperty("status").GetInt32());

        Assert.True(
            root.TryGetProperty("traceId", out _));

        Assert.DoesNotContain(
            "Sensitive internal test exception",
            json);
    }

    private sealed class TestExceptionEndpointStartupFilter
        : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(
            Action<IApplicationBuilder> next)
        {
            return app =>
            {
                next(app);

                app.UseEndpoints(endpoints =>
                {
                    endpoints.MapGet(
                        "/test-exception",
                        context =>
                            throw new InvalidOperationException(
                                "Sensitive internal test exception"));
                });
            };
        }
    }
}