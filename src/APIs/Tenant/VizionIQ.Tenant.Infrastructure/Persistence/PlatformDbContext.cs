using Microsoft.EntityFrameworkCore;
using TenantEntity = global::VizionIQ.Tenant.Domain.Tenants.Tenant;
using VizionIQ.Tenant.Domain.Tenants.Memberships;

namespace VizionIQ.Platform.Infrastructure.Persistence;

public sealed class PlatformDbContext(
    DbContextOptions<PlatformDbContext> options)
    : DbContext(options)
{
    public DbSet<TenantEntity> Tenants => Set<TenantEntity>();
    public DbSet<TenantMembership> TenantMemberships =>
    Set<TenantMembership>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PlatformDbContext).Assembly);
    }
}