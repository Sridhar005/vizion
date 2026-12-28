using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VizionIQ.Platform.Infrastructure.Persistence;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class DatabaseIsolationTests
{
    [Trait("Category", "Database")]
    [Fact]
    public async Task TestFactory_UsesVizioniqTestDatabase()
    {
        await using var factory =
            new PlatformDatabaseTestFactory();

        using var scope =
            factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<PlatformDbContext>();

        var connection =
            dbContext.Database.GetDbConnection();

        Assert.Equal(
            "vizioniq_test",
            connection.Database);

        Assert.True(
            await dbContext.Database.CanConnectAsync());
    }
}