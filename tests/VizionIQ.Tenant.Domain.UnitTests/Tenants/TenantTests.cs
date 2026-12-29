using VizionIQ.Platform.Domain.Tenants;
using VizionIQ.Platform.Domain.Tenants.Events;
using VizionIQ.Platform.Domain.Tenants.ValueObjects;
using VizionIQ.SharedKernel.Domain.Exceptions;

namespace VizionIQ.Platform.Domain.UnitTests.Tenants;

public sealed class TenantTests
{
    [Fact]
    public void Create_WithValidName_ShouldCreateActiveTenant()
    {
        var id = TenantId.New();

        var tenant = Tenant.Create(
            id,
            "Hyderabad Security",
            DateTimeOffset.UtcNow);

        Assert.Equal(id, tenant.Id);
        Assert.Equal("Hyderabad Security", tenant.Name);
        Assert.Equal(TenantStatus.Active, tenant.Status);
    }

    [Fact]
    public void Create_ShouldTrimTenantName()
    {
        var tenant = Tenant.Create(
            TenantId.New(),
            "  Hyderabad Security  ",
            DateTimeOffset.UtcNow);

        Assert.Equal("Hyderabad Security", tenant.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidName_ShouldThrowDomainException(
        string? name)
    {
        var exception = Assert.Throws<DomainException>(
            () => Tenant.Create(
                TenantId.New(),
                name!,
                DateTimeOffset.UtcNow));

        Assert.Equal("TENANT_NAME_REQUIRED", exception.ErrorCode);
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ShouldThrow()
    {
        var name = new string('A', Tenant.MaxNameLength + 1);

        var exception = Assert.Throws<DomainException>(
            () => Tenant.Create(
                TenantId.New(),
                name,
                DateTimeOffset.UtcNow));

        Assert.Equal("TENANT_NAME_TOO_LONG", exception.ErrorCode);
    }

    [Fact]
    public void Create_WithMaxLengthName_ShouldSucceed()
    {
        var name = new string('A', Tenant.MaxNameLength);

        var tenant = Tenant.Create(
            TenantId.New(),
            name,
            DateTimeOffset.UtcNow);

        Assert.Equal(name, tenant.Name);
    }

    [Fact]
    public void Create_WithDefaultTenantId_ShouldThrow()
    {
        var exception = Assert.Throws<DomainException>(
            () => Tenant.Create(
                default,
                "Valid Tenant",
                DateTimeOffset.UtcNow));

        Assert.Equal("TENANT_ID_INVALID", exception.ErrorCode);
    }

    [Fact]
    public void Create_ShouldRaiseTenantCreatedEvent()
    {
        var id = TenantId.New();
        var occurredOn = DateTimeOffset.UtcNow;

        var tenant = Tenant.Create(
            id,
            "Hyderabad Security",
            occurredOn);

        var domainEvent =
            Assert.IsType<TenantCreatedDomainEvent>(
                Assert.Single(tenant.DomainEvents));

        Assert.Equal(id, domainEvent.TenantId);
        Assert.Equal("Hyderabad Security", domainEvent.Name);
        Assert.Equal(occurredOn, domainEvent.OccurredOnUtc);
        Assert.NotEqual(Guid.Empty, domainEvent.EventId);
    }

    [Fact]
    public void Suspend_ActiveTenant_ShouldChangeStatusAndRaiseEvent()
    {
        var tenant = CreateTenant();
        tenant.ClearDomainEvents();

        tenant.Suspend(DateTimeOffset.UtcNow);

        Assert.Equal(TenantStatus.Suspended, tenant.Status);
        Assert.IsType<TenantSuspendedDomainEvent>(
            Assert.Single(tenant.DomainEvents));
    }

    [Fact]
    public void Suspend_AlreadySuspendedTenant_ShouldThrow()
    {
        var tenant = CreateTenant();

        tenant.Suspend(DateTimeOffset.UtcNow);

        var exception = Assert.Throws<DomainException>(
            () => tenant.Suspend(DateTimeOffset.UtcNow));

        Assert.Equal("TENANT_ALREADY_SUSPENDED", exception.ErrorCode);
    }

    [Fact]
    public void Activate_SuspendedTenant_ShouldChangeStatusAndRaiseEvent()
    {
        var tenant = CreateTenant();

        tenant.Suspend(DateTimeOffset.UtcNow);
        tenant.ClearDomainEvents();

        tenant.Activate(DateTimeOffset.UtcNow);

        Assert.Equal(TenantStatus.Active, tenant.Status);
        Assert.IsType<TenantActivatedDomainEvent>(
            Assert.Single(tenant.DomainEvents));
    }

    [Fact]
    public void Activate_AlreadyActiveTenant_ShouldThrow()
    {
        var tenant = CreateTenant();

        var exception = Assert.Throws<DomainException>(
            () => tenant.Activate(DateTimeOffset.UtcNow));

        Assert.Equal("TENANT_ALREADY_ACTIVE", exception.ErrorCode);
    }

    [Fact]
    public void LifecycleTransitions_ShouldPreserveEventOrder()
    {
        var tenant = CreateTenant();

        tenant.ClearDomainEvents();

        tenant.Suspend(DateTimeOffset.UtcNow);
        tenant.Activate(DateTimeOffset.UtcNow);

        Assert.Collection(
            tenant.DomainEvents,
            first => Assert.IsType<TenantSuspendedDomainEvent>(first),
            second => Assert.IsType<TenantActivatedDomainEvent>(second));
    }

    private static Tenant CreateTenant()
    {
        return Tenant.Create(
            TenantId.New(),
            "Test Tenant",
            DateTimeOffset.UtcNow);
    }
}