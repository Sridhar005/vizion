using VizionIQ.Platform.Domain.Tenants.ValueObjects;

namespace VizionIQ.Platform.Domain.UnitTests.Tenants.ValueObjects;

public sealed class TenantIdTests
{
    [Fact]
    public void New_ShouldGenerateNonEmptyGuid()
    {
        var tenantId = TenantId.New();

        Assert.NotEqual(Guid.Empty, tenantId.Value);
    }

    [Fact]
    public void New_ShouldGenerateUniqueIdentifiers()
    {
        var first = TenantId.New();
        var second = TenantId.New();

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Constructor_WithValidGuid_ShouldStoreValue()
    {
        var guid = Guid.NewGuid();

        var tenantId = new TenantId(guid);

        Assert.Equal(guid, tenantId.Value);
    }

    [Fact]
    public void Constructor_WithEmptyGuid_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(
            () => new TenantId(Guid.Empty));
    }

    [Fact]
    public void From_WithValidGuid_ShouldCreateTenantId()
    {
        var guid = Guid.NewGuid();

        var tenantId = TenantId.From(guid);

        Assert.Equal(guid, tenantId.Value);
    }

    [Fact]
    public void From_WithEmptyGuid_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(
            () => TenantId.From(Guid.Empty));
    }

    [Fact]
    public void TenantIds_WithSameGuid_ShouldBeEqual()
    {
        var guid = Guid.NewGuid();

        var first = TenantId.From(guid);
        var second = TenantId.From(guid);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void TenantIds_WithDifferentGuids_ShouldNotBeEqual()
    {
        var first = TenantId.New();
        var second = TenantId.New();

        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }

    [Fact]
    public void TenantId_ToString_ShouldReturnGuidString()
    {
        var guid = Guid.NewGuid();
        var tenantId = TenantId.From(guid);

        Assert.Equal(guid.ToString(), tenantId.ToString());
    }

    [Fact]
    public void TenantIds_ShouldWorkCorrectlyInHashSet()
    {
        var guid = Guid.NewGuid();

        var ids = new HashSet<TenantId>
        {
            TenantId.From(guid),
            TenantId.From(guid),
            TenantId.New()
        };

        Assert.Equal(2, ids.Count);
    }

    [Fact]
    public void DefaultTenantId_ShouldContainEmptyGuid()
    {
        TenantId tenantId = default;

        Assert.Equal(Guid.Empty, tenantId.Value);
    }
}