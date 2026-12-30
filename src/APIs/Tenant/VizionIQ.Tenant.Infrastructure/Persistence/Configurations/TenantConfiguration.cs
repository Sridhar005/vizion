using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VizionIQ.Tenant.Domain.Tenants.ValueObjects;
using TenantEntity = global::VizionIQ.Tenant.Domain.Tenants.Tenant;

namespace VizionIQ.Platform.Infrastructure.Persistence.Configurations;

public sealed class TenantConfiguration
    : IEntityTypeConfiguration<TenantEntity>
{
    public void Configure(EntityTypeBuilder<TenantEntity> builder)
    {
        builder.ToTable("tenants", "platform");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => TenantId.From(value))
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasMaxLength(TenantEntity.MaxNameLength)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.Ignore(x => x.DomainEvents);
    }
}