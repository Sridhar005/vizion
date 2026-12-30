using TenantEntity = global::VizionIQ.Tenant.Domain.Tenants.Tenant;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VizionIQ.Tenant.Domain.Tenants;
using VizionIQ.Tenant.Domain.Tenants.Memberships;
using VizionIQ.Tenant.Domain.Tenants.ValueObjects;
using VizionIQ.Platform.Infrastructure.Persistence;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class TenantMembershipPersistenceTests
{
    [Trait("Category", "Database")]
    [Fact]
    public async Task Membership_CanBePersistedAndRetrieved_WithoutLeavingTestData()
    {
        await using var factory = new PlatformDatabaseTestFactory();

        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<PlatformDbContext>();

        // Never write to the development database.
        Assert.Equal(
            "vizioniq_test",
            dbContext.Database.GetDbConnection().Database);

        var tenantId = TenantId.New();
        var userId = Guid.NewGuid();

        await using (var transaction =
            await dbContext.Database.BeginTransactionAsync())
        {
            var tenant = TenantEntity.Create(
                tenantId,
                $"MembershipTest-{Guid.NewGuid():N}",
                DateTimeOffset.UtcNow);

            var membership = TenantMembership.Create(
                tenantId,
                userId);

            dbContext.Tenants.Add(tenant);
            dbContext.TenantMemberships.Add(membership);

            await dbContext.SaveChangesAsync();

            dbContext.ChangeTracker.Clear();

            var savedMembership = await dbContext.TenantMemberships
                .AsNoTracking()
                .SingleAsync(x =>
                    x.TenantId == tenantId &&
                    x.UserId == userId);

            Assert.Equal(membership.Id, savedMembership.Id);
            Assert.Equal(tenantId, savedMembership.TenantId);
            Assert.Equal(userId, savedMembership.UserId);
            Assert.True(savedMembership.IsActive);

            await transaction.RollbackAsync();
        }

        // Verify rollback using a fresh DbContext.
        using var verificationScope =
            factory.Services.CreateScope();

        var verificationDb =
            verificationScope.ServiceProvider
                .GetRequiredService<PlatformDbContext>();

        var tenantExists = await verificationDb.Tenants
            .AsNoTracking()
            .AnyAsync(x => x.Id == tenantId);

        var membershipExists = await verificationDb.TenantMemberships
            .AsNoTracking()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.UserId == userId);

        Assert.False(tenantExists);
        Assert.False(membershipExists);
    }
}