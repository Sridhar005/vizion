using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using VizionIQ.Platform.Api.ExceptionHandling;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Formatting.Compact;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog.Core;

var builder = WebApplication.CreateBuilder(args);

var enableConsoleExporter =
    builder.Configuration.GetValue<bool>(
        "Observability:EnableConsoleExporter");

// Structured JSON Logging
builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .MinimumLevel.Override(
            "Microsoft.AspNetCore",
            Serilog.Events.LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .Enrich.WithProperty(
            "ServiceName",
            "VizionIQ.Platform.Api")
        .WriteTo.Console(
            new RenderedCompactJsonFormatter());

    // Optional test sink registered through DI.
   var testSink = services.GetService<Serilog.Core.ILogEventSink>();

    if (testSink is not null)
    {
        configuration.WriteTo.Sink(testSink);
    }
});


// OpenTelemetry Configuration
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource =>
    {
        resource.AddService(
            serviceName: "VizionIQ.Platform.Api",
            serviceVersion: "1.0.0");
    })
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation();
            if (builder.Environment.IsDevelopment() && enableConsoleExporter)
            {
                tracing.AddConsoleExporter();
            }

    })
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation();
             if (builder.Environment.IsDevelopment() && enableConsoleExporter)
            {
                metrics.AddConsoleExporter();
            }
    });

// API Documentation
builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Health Checks
builder.Services.AddHealthChecks()
    .AddCheck(
        "self",
        () => HealthCheckResult.Healthy(),
        tags: new[] { "live" });

var app = builder.Build();

app.UseExceptionHandler();
app.UseSerilogRequestLogging();

// OpenAPI - Development only
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("VizionIQ Platform API")
            .WithTheme(ScalarTheme.BluePlanet);
    });
}

app.UseHttpsRedirection();

// Liveness
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});

// Readiness
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = _ => true
});

// Versioned API endpoints
var apiV1 = app.MapGroup("/api/v1")
    .WithGroupName("v1");

apiV1.MapGet("/status", () =>
{
    return Results.Ok(new
    {
        service = "VizionIQ.Platform.Api",
        version = "v1",
        status = "Running",
        timestamp = DateTimeOffset.UtcNow
    });
})
.WithName("GetPlatformStatus")
.WithTags("Platform");

app.Run();

public partial class Program { }