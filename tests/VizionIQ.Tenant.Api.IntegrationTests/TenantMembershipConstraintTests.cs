using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using VizionIQ.Platform.Domain.Tenants;
using VizionIQ.Platform.Domain.Tenants.Memberships;
using VizionIQ.Platform.Domain.Tenants.ValueObjects;
using VizionIQ.Platform.Infrastructure.Persistence;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class TenantMembershipConstraintTests
{
    [Trait("Category", "Database")]
    [Fact]
    public async Task DuplicateMembership_IsRejectedByPostgreSql()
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

        var tenantId = TenantId.New();
        var userId = Guid.NewGuid();

        var tenant = Tenant.Create(
            tenantId,
            $"MembershipConstraint-{Guid.NewGuid():N}",
            DateTimeOffset.UtcNow);

        dbContext.Tenants.Add(tenant);

        await dbContext.SaveChangesAsync();

        var firstMembership =
            TenantMembership.Create(tenantId, userId);

        dbContext.TenantMemberships.Add(firstMembership);

        await dbContext.SaveChangesAsync();

        dbContext.ChangeTracker.Clear();

        var duplicateMembership =
            TenantMembership.Create(tenantId, userId);

        dbContext.TenantMemberships.Add(duplicateMembership);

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