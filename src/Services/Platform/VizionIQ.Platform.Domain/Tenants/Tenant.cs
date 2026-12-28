using VizionIQ.Platform.Domain.Tenants.Events;
using VizionIQ.Platform.Domain.Tenants.ValueObjects;
using VizionIQ.SharedKernel.Domain.Entities;
using VizionIQ.SharedKernel.Domain.Exceptions;

namespace VizionIQ.Platform.Domain.Tenants;

public sealed class Tenant : AggregateRoot<TenantId>
{
    public const int MaxNameLength = 200;

    private Tenant(TenantId id, string name)
        : base(id)
    {
        Name = name;
        Status = TenantStatus.Active;
    }

    public string Name { get; private set; }

    public TenantStatus Status { get; private set; }

    public static Tenant Create(
        TenantId id,
        string name,
        DateTimeOffset occurredOnUtc)
    {
        if (id == default)
        {
            throw new DomainException(
                "TENANT_ID_INVALID",
                "Tenant ID cannot be empty.");
        }

        ValidateName(name);

        var tenant = new Tenant(id, name.Trim());

        tenant.RaiseDomainEvent(
            new TenantCreatedDomainEvent(
                Guid.NewGuid(),
                occurredOnUtc,
                id,
                tenant.Name));

        return tenant;
    }

    public void Suspend(DateTimeOffset occurredOnUtc)
    {
        if (Status == TenantStatus.Suspended)
        {
            throw new DomainException(
                "TENANT_ALREADY_SUSPENDED",
                "Tenant is already suspended.");
        }

        Status = TenantStatus.Suspended;

        RaiseDomainEvent(
            new TenantSuspendedDomainEvent(
                Guid.NewGuid(),
                occurredOnUtc,
                Id));
    }

    public void Activate(DateTimeOffset occurredOnUtc)
    {
        if (Status == TenantStatus.Active)
        {
            throw new DomainException(
                "TENANT_ALREADY_ACTIVE",
                "Tenant is already active.");
        }

        Status = TenantStatus.Active;

        RaiseDomainEvent(
            new TenantActivatedDomainEvent(
                Guid.NewGuid(),
                occurredOnUtc,
                Id));
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException(
                "TENANT_NAME_REQUIRED",
                "Tenant name is required.");
        }

        if (name.Trim().Length > MaxNameLength)
        {
            throw new DomainException(
                "TENANT_NAME_TOO_LONG",
                $"Tenant name cannot exceed {MaxNameLength} characters.");
        }
    }
}