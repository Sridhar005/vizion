using TenantEntity = global::VizionIQ.Tenant.Domain.Tenants.Tenant;
using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VizionIQ.Tenant.Domain.Tenants;
using VizionIQ.Tenant.Domain.Tenants.Memberships;
using VizionIQ.Tenant.Domain.Tenants.ValueObjects;
using VizionIQ.Tenant.Infrastructure.Persistence;

namespace VizionIQ.Tenant.Api.IntegrationTests;

public sealed class TenantAuthorizationTests
{
    [Trait("Category", "Database")]
    [Fact]
    public async Task User_CanAccessOwnTenant_ButNotAnotherTenant()
    {
        await using var factory =
            new PlatformDatabaseTestFactory()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureTestServices(services =>
                    {
                        services.AddAuthentication("Test")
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

        var tenantA = TenantId.New();
        var tenantB = TenantId.New();
        var userId = Guid.NewGuid();

        using var setupScope = factory.Services.CreateScope();

        var db = setupScope.ServiceProvider
            .GetRequiredService<PlatformDbContext>();

        Assert.Equal(
            "vizioniq_test",
            db.Database.GetDbConnection().Database);

        try
        {
            db.Tenants.Add(TenantEntity.Create(
                tenantA,
                $"TenantA-{Guid.NewGuid():N}",
                DateTimeOffset.UtcNow));

            db.Tenants.Add(TenantEntity.Create(
                tenantB,
                $"TenantB-{Guid.NewGuid():N}",
                DateTimeOffset.UtcNow));

            db.TenantMemberships.Add(
                TenantMembership.Create(tenantA, userId));

            // Commit setup data so HTTP request can read it.
            await db.SaveChangesAsync();

            using var client = factory.CreateClient();

            client.DefaultRequestHeaders.Add(
                "X-Test-UserId",
                userId.ToString("D"));

            client.DefaultRequestHeaders.Add(
                "X-Tenant-Id",
                tenantA.Value.ToString("D"));

            using var ownResponse =
                await client.GetAsync("/api/v1/tenant-context");

            Assert.Equal(
                HttpStatusCode.OK,
                ownResponse.StatusCode);

            client.DefaultRequestHeaders.Remove("X-Tenant-Id");

            client.DefaultRequestHeaders.Add(
                "X-Tenant-Id",
                tenantB.Value.ToString("D"));

            using var otherResponse =
                await client.GetAsync("/api/v1/tenant-context");

            Assert.Equal(
                HttpStatusCode.Forbidden,
                otherResponse.StatusCode);
        }
        finally
        {
            // Delete dependent records first.
            await db.TenantMemberships
                .Where(x => x.TenantId == tenantA)
                .ExecuteDeleteAsync();

            await db.Tenants
                .Where(x =>
                    x.Id == tenantA ||
                    x.Id == tenantB)
                .ExecuteDeleteAsync();
        }
    }

    [Trait("Category", "Database")]
[Fact]
public async Task MissingTenantHeader_ReturnsForbidden()
{
    await using var factory =
        new PlatformDatabaseTestFactory()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddAuthentication("Test")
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
        "X-Test-UserId",
        Guid.NewGuid().ToString("D"));

    using var response =
        await client.GetAsync("/api/v1/tenant-context");

    Assert.Equal(
        HttpStatusCode.Forbidden,
        response.StatusCode);
}

[Trait("Category", "Database")]
[Theory]
[InlineData("invalid-tenant-id")]
[InlineData("00000000-0000-0000-0000-000000000000")]
public async Task InvalidTenantId_ReturnsForbidden(
    string invalidTenantId)
{
    await using var factory =
        new PlatformDatabaseTestFactory()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddAuthentication("Test")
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
        "X-Test-UserId",
        Guid.NewGuid().ToString("D"));

    client.DefaultRequestHeaders.Add(
        "X-Tenant-Id",
        invalidTenantId);

    using var response =
        await client.GetAsync("/api/v1/tenant-context");

    Assert.Equal(
        HttpStatusCode.Forbidden,
        response.StatusCode);
}

[Trait("Category", "Database")]
[Fact]
public async Task MissingOidClaim_ReturnsForbidden()
{
    await using var factory =
        new PlatformDatabaseTestFactory()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddAuthentication("Test")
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

    // No X-Test-UserId header means no oid claim.
    client.DefaultRequestHeaders.Add(
        "X-Tenant-Id",
        Guid.NewGuid().ToString("D"));

    using var response =
        await client.GetAsync("/api/v1/tenant-context");

    Assert.Equal(
        HttpStatusCode.Forbidden,
        response.StatusCode);
}

[Trait("Category", "Database")]
[Fact]
public async Task InactiveMembership_ReturnsForbidden()
{
    await using var factory =
        new PlatformDatabaseTestFactory()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddAuthentication("Test")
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

    var tenantId = TenantId.New();
    var userId = Guid.NewGuid();

    using var scope = factory.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<PlatformDbContext>();

    Assert.Equal(
        "vizioniq_test",
        db.Database.GetDbConnection().Database);

    try
    {
        db.Tenants.Add(TenantEntity.Create(
            tenantId,
            $"InactiveTest-{Guid.NewGuid():N}",
            DateTimeOffset.UtcNow));

        var membership =
            TenantMembership.Create(tenantId, userId);

        membership.Deactivate();

        db.TenantMemberships.Add(membership);

        await db.SaveChangesAsync();

        using var client = factory.CreateClient();

        client.DefaultRequestHeaders.Add(
            "X-Test-UserId",
            userId.ToString("D"));

        client.DefaultRequestHeaders.Add(
            "X-Tenant-Id",
            tenantId.Value.ToString("D"));

        using var response =
            await client.GetAsync("/api/v1/tenant-context");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }
    finally
    {
        await db.TenantMemberships
            .Where(x => x.TenantId == tenantId)
            .ExecuteDeleteAsync();

        await db.Tenants
            .Where(x => x.Id == tenantId)
            .ExecuteDeleteAsync();
    }
}

[Trait("Category", "Database")]
[Fact]
public async Task TenantEndpoint_WithoutAuthentication_ReturnsUnauthorized()
{
    await using var factory =
        new PlatformDatabaseTestFactory();

    using var client = factory.CreateClient();

    client.DefaultRequestHeaders.Add(
        "X-Tenant-Id",
        Guid.NewGuid().ToString("D"));

    using var response =
        await client.GetAsync("/api/v1/tenant-context");

    Assert.Equal(
        HttpStatusCode.Unauthorized,
        response.StatusCode);
}

[Trait("Category", "Database")]
[Fact]
public async Task SuspendedTenant_ReturnsForbidden()
{
    await using var factory =
        new PlatformDatabaseTestFactory()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddAuthentication("Test")
                        .AddScheme<
                            AuthenticationSchemeOptions,
                            TestAuthenticationHandler>(
                            "Test",
                            _ => { });

                    services.PostConfigure<AuthenticationOptions>(
                        options =>
                        {
                            options.DefaultAuthenticateScheme = "Test";
                            options.DefaultChallengeScheme = "Test";
                            options.DefaultForbidScheme = "Test";
                        });
                });
            });

    var tenantId = TenantId.New();
    var userId = Guid.NewGuid();

    using var scope = factory.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<PlatformDbContext>();

    Assert.Equal(
        "vizioniq_test",
        db.Database.GetDbConnection().Database);

    try
    {
        var tenant = TenantEntity.Create(
            tenantId,
            $"SuspendedTest-{Guid.NewGuid():N}",
            DateTimeOffset.UtcNow);

        tenant.Suspend(DateTimeOffset.UtcNow);

        db.Tenants.Add(tenant);

        db.TenantMemberships.Add(
            TenantMembership.Create(tenantId, userId));

        await db.SaveChangesAsync();

        using var client = factory.CreateClient();

        client.DefaultRequestHeaders.Add(
            "X-Test-UserId",
            userId.ToString("D"));

        client.DefaultRequestHeaders.Add(
            "X-Tenant-Id",
            tenantId.Value.ToString("D"));

        using var response =
            await client.GetAsync("/api/v1/tenant-context");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }
    finally
    {
        await db.TenantMemberships
            .Where(x => x.TenantId == tenantId)
            .ExecuteDeleteAsync();

        await db.Tenants
            .Where(x => x.Id == tenantId)
            .ExecuteDeleteAsync();
    }
}
}