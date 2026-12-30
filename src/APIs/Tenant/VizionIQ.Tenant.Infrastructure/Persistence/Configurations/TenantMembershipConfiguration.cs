using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TenantEntity = global::VizionIQ.Tenant.Domain.Tenants.Tenant;
using VizionIQ.Tenant.Domain.Tenants.Memberships;
using VizionIQ.Tenant.Domain.Tenants.ValueObjects;

namespace VizionIQ.Tenant.Infrastructure.Persistence.Configurations;

public sealed class TenantMembershipConfiguration
    : IEntityTypeConfiguration<TenantMembership>
{
    public void Configure(
        EntityTypeBuilder<TenantMembership> builder)
    {
        builder.ToTable("tenant_memberships", "platform");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.TenantId)
            .HasConversion(
                id => id.Value,
                value => TenantId.From(value))
            .IsRequired();

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.UserId
        }).IsUnique();

        builder.HasIndex(x => x.UserId);

        builder.HasOne<TenantEntity>()
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
