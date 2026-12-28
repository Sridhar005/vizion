using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class HttpMetricsTests
{
    [Fact]
    public async Task StatusEndpoint_RecordsHttpRequestDurationMetric()
    {
        var measurements = new ConcurrentBag<double>();

        using var listener = new MeterListener
        {
            InstrumentPublished = (instrument, meterListener) =>
            {
                if (instrument.Meter.Name == "Microsoft.AspNetCore.Hosting" &&
                    instrument.Name == "http.server.request.duration")
                {
                    meterListener.EnableMeasurementEvents(instrument);
                }
            }
        };

        listener.SetMeasurementEventCallback<double>(
            (instrument, measurement, tags, state) =>
            {
                if (instrument.Name == "http.server.request.duration")
                {
                    measurements.Add(measurement);
                }
            });

        listener.Start();

        await using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        // Generate multiple requests to verify metric collection.
        for (var i = 0; i < 5; i++)
        {
            using var response =
                await client.GetAsync("/api/v1/status");

            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);
        }

        Assert.Contains(
            measurements,
            duration => duration >= 0);
    }
}