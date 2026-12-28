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
using VizionIQ.Platform.Api.Authentication;
using VizionIQ.Platform.Api.Authorization;
using VizionIQ.Platform.Api.MultiTenancy;
using VizionIQ.Platform.Application.Abstractions.MultiTenancy;
using VizionIQ.Platform.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authorization;
using VizionIQ.Platform.Api.Authorization.TenantAccess;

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
builder.Services.AddPlatformAuthentication(builder.Configuration);
builder.Services.AddPlatformInfrastructure(builder.Configuration);
builder.Services.AddScoped<CurrentTenant>();

builder.Services.AddScoped<ICurrentTenant>(
    sp => sp.GetRequiredService<CurrentTenant>());
builder.Services.AddPlatformAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAuthorizationHandler,TenantAccessAuthorizationHandler>();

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
app.UseAuthentication();
app.UseAuthorization();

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

// Public Platform Status Endpoint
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

apiV1.MapGet("/secure-status", () =>
{
    return Results.Ok(new
    {
        service = "VizionIQ.Platform.Api",
        authenticated = true
    });
})
.RequireAuthorization()
.WithName("GetSecurePlatformStatus")
.WithTags("Platform");

apiV1.MapGet("/admin-status", () =>
{
    return Results.Ok(new
    {
        service = "VizionIQ.Platform.Api",
        role = "PlatformAdmin",
        status = "Authorized"
    });
})
.RequireAuthorization(
    PlatformAuthorizationPolicies.PlatformAdmin)
.WithName("GetAdminPlatformStatus")
.WithTags("Platform");

apiV1.MapGet("/tenant-context",
    (ICurrentTenant currentTenant) =>
    {
        if (!currentTenant.IsResolved ||
            currentTenant.TenantId is null)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Tenant context not resolved.");
        }

        return Results.Ok(new
        {
            tenantId = currentTenant.TenantId.Value.Value,
            resolved = true
        });
    })
    .RequireAuthorization(
        PlatformAuthorizationPolicies.TenantMember)
    .WithName("GetTenantContext")
    .WithTags("MultiTenancy");

app.Run();

public partial class Program { }
