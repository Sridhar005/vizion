using VizionIQ.Platform.Domain.Tenants.Memberships;
using VizionIQ.Platform.Domain.Tenants.ValueObjects;
using VizionIQ.SharedKernel.Domain.Exceptions;

namespace VizionIQ.Platform.Domain.UnitTests.Tenants;

public sealed class TenantMembershipTests
{
    [Fact]
    public void Create_WithValidUserId_CreatesActiveMembership()
    {
        var tenantId = TenantId.New();
        var userId = Guid.NewGuid();

        var membership = TenantMembership.Create(
            tenantId,
            userId);

        Assert.NotEqual(Guid.Empty, membership.Id);
        Assert.Equal(tenantId, membership.TenantId);
        Assert.Equal(userId, membership.UserId);
        Assert.True(membership.IsActive);
    }

    [Fact]
    public void Create_WithEmptyUserId_ThrowsDomainException()
    {
        var tenantId = TenantId.New();

        Assert.Throws<DomainException>(() =>
            TenantMembership.Create(
                tenantId,
                Guid.Empty));
    }

    [Fact]
    public void Deactivate_ActiveMembership_BecomesInactive()
    {
        var membership = TenantMembership.Create(
            TenantId.New(),
            Guid.NewGuid());

        membership.Deactivate();

        Assert.False(membership.IsActive);
    }

    [Fact]
    public void Deactivate_InactiveMembership_ThrowsDomainException()
    {
        var membership = TenantMembership.Create(
            TenantId.New(),
            Guid.NewGuid());

        membership.Deactivate();

        Assert.Throws<DomainException>(() =>
            membership.Deactivate());
    }
}