using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VizionIQ.Platform.Domain.Tenants;
using VizionIQ.Platform.Domain.Tenants.ValueObjects;

namespace VizionIQ.Platform.Infrastructure.Persistence.Configurations;
public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants", "platform");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => TenantId.From(value))
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasMaxLength(Tenant.MaxNameLength)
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