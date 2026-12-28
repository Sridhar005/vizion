using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VizionIQ.Platform.Infrastructure.Persistence;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class DatabaseConnectivityTests
{
    [Trait("Category", "Database")]
    [Fact]
    public async Task PlatformDatabase_CanConnect()
    {
        await using var factory =
            new PlatformDatabaseTestFactory();

        using var scope =
            factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<PlatformDbContext>();

        var canConnect =
            await dbContext.Database.CanConnectAsync();

        Assert.True(canConnect);
    }
}