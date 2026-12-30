using TenantEntity = global::VizionIQ.Tenant.Domain.Tenants.Tenant;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using VizionIQ.Tenant.Domain.Tenants;
using VizionIQ.Tenant.Domain.Tenants.ValueObjects;
using VizionIQ.Platform.Infrastructure.Persistence;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class TenantConstraintTests
{
    [Trait("Category", "Database")]
    [Fact]
    public async Task DuplicateTenantName_IsRejectedByPostgreSql()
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

        var tenantName =
            $"UniqueTest-{Guid.NewGuid():N}";

        var firstTenant = TenantEntity.Create(
            TenantId.New(),
            tenantName,
            DateTimeOffset.UtcNow);

        dbContext.Tenants.Add(firstTenant);

        await dbContext.SaveChangesAsync();

        dbContext.ChangeTracker.Clear();

        var duplicateTenant = TenantEntity.Create(
            TenantId.New(),
            tenantName,
            DateTimeOffset.UtcNow);

        dbContext.Tenants.Add(duplicateTenant);

        var exception =
            await Assert.ThrowsAsync<DbUpdateException>(
                () => dbContext.SaveChangesAsync());

        var postgresException =
            Assert.IsType<PostgresException>(
                exception.InnerException);

        Assert.Equal(
            PostgresErrorCodes.UniqueViolation,
            postgresException.SqlState);

        await transaction.RollbackAsync();
    }
}