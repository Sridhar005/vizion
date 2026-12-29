using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using VizionIQ.Platform.Domain.Tenants.Memberships;
using VizionIQ.Platform.Domain.Tenants.ValueObjects;
using VizionIQ.Platform.Infrastructure.Persistence;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class TenantForeignKeyTests
{
    [Trait("Category", "Database")]
    [Fact]
    public async Task Membership_WithNonExistingTenant_IsRejected()
    {
        await using var factory =
            new PlatformDatabaseTestFactory();

        using var scope =
            factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<PlatformDbContext>();

        Assert.Equal(
            "vizioniq_test",
            dbContext.Database.GetDbConnection().Database);

        await using var transaction =
            await dbContext.Database.BeginTransactionAsync();

        var membership = TenantMembership.Create(
            TenantId.New(),
            Guid.NewGuid());

        dbContext.TenantMemberships.Add(membership);

        var exception =
            await Assert.ThrowsAsync<DbUpdateException>(
                () => dbContext.SaveChangesAsync());

        var postgresException =
            Assert.IsType<PostgresException>(
                exception.InnerException);

        Assert.Equal(
            PostgresErrorCodes.ForeignKeyViolation,
            postgresException.SqlState);

        await transaction.RollbackAsync();
    }
}