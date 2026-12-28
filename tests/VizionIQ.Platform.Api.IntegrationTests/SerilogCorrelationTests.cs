using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Serilog.Core;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class SerilogCorrelationTests
{
    [Fact]
    public async Task RequestLog_ContainsMatchingTraceId()
    {
        var sink = new InMemoryLogSink();
        var activities = new ConcurrentBag<Activity>();

        // Generate unique W3C Trace Context identifiers
        var traceId = ActivityTraceId.CreateRandom();
        var parentSpanId = ActivitySpanId.CreateRandom();

        using var listener = new ActivityListener
        {
            ShouldListenTo = source =>
                source.Name == "Microsoft.AspNetCore",

            Sample = (ref ActivityCreationOptions<ActivityContext> _) =>
                ActivitySamplingResult.AllDataAndRecorded,

            ActivityStopped = activity =>
            {
                if (activity.Kind == ActivityKind.Server)
                {
                    activities.Add(activity);
                }
            }
        };

        ActivitySource.AddActivityListener(listener);

        // Create test server with in-memory Serilog sink
        await using var factory =
            new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        services.AddSingleton<ILogEventSink>(sink);
                    });
                });

        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/v1/status");

        // Propagate W3C Trace Context
        request.Headers.TryAddWithoutValidation(
            "traceparent",
            $"00-{traceId}-{parentSpanId}-01");

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Find only the activity matching our unique Trace ID
        var requestActivity = Assert.Single(
            activities,
            activity =>
                activity.TraceId == traceId &&
                activity.DisplayName.Contains("/api/v1/status"));

        // Find only the Serilog request log matching our Trace ID
        var requestLog = Assert.Single(
            sink.Events,
            log =>
                log.TraceId == traceId &&
                log.Properties.ContainsKey("Elapsed"));

        // Verify OpenTelemetry and Serilog correlation
        Assert.Equal(
            requestActivity.TraceId.ToString(),
            requestLog.TraceId.ToString());

        Assert.Equal(
            ActivityKind.Server,
            requestActivity.Kind);
    }
}