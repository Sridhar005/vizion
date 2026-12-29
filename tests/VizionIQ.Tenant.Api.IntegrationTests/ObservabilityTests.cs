using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class ObservabilityTests
{
    [Fact]
    public async Task StatusEndpoint_GeneratesHttpServerTrace()
    {
        var activities = new ConcurrentBag<Activity>();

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

        await using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        using var response =
            await client.GetAsync("/api/v1/status");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        Assert.Contains(
            activities,
            activity =>
                activity.DisplayName.Contains(
                    "/api/v1/status") &&
                activity.TraceId != default &&
                activity.SpanId != default);
    }
}