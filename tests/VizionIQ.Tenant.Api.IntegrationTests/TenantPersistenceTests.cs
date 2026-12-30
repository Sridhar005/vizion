using TenantEntity = global::VizionIQ.Tenant.Domain.Tenants.Tenant;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VizionIQ.Tenant.Domain.Tenants;
using VizionIQ.Tenant.Domain.Tenants.ValueObjects;
using VizionIQ.Platform.Infrastructure.Persistence;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class TenantPersistenceTests
{
    [Trait("Category", "Database")]
    [Fact]
    public async Task Tenant_CanBePersistedAndRetrieved()
    {
        await using var factory =
            new PlatformDatabaseTestFactory();

        using var scope =
            factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<PlatformDbContext>();

        // Safety: Never write test data to development database.
        var databaseName =
            dbContext.Database.GetDbConnection().Database;

        Assert.Equal("vizioniq_test", databaseName);

        await using var transaction =
            await dbContext.Database.BeginTransactionAsync();

        var tenantId = TenantId.New();

        var tenantName =
            $"IntegrationTest-{Guid.NewGuid():N}";

        var tenant = TenantEntity.Create(
            tenantId,
            tenantName,
            DateTimeOffset.UtcNow);

        dbContext.Tenants.Add(tenant);

        await dbContext.SaveChangesAsync();

        dbContext.ChangeTracker.Clear();

        var savedTenant = await dbContext.Tenants
            .AsNoTracking()
            .SingleAsync(x => x.Id == tenantId);

        Assert.Equal(tenantId, savedTenant.Id);
        Assert.Equal(tenantName, savedTenant.Name);
        Assert.Equal(TenantStatus.Active, savedTenant.Status);

        // Explicit rollback ensures no test data remains.
        await transaction.RollbackAsync();
    }
}
