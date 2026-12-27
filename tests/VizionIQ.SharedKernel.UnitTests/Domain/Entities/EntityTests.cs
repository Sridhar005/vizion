
using VizionIQ.SharedKernel.Domain.Entities;

namespace VizionIQ.SharedKernel.UnitTests.Domain.Entities;

public sealed class EntityTests
{
    private sealed class TestEntity(Guid id) : Entity<Guid>(id);

    private sealed class AnotherTestEntity(Guid id) : Entity<Guid>(id);

    [Fact]
    public void Constructor_WithValidId_ShouldCreateEntity()
    {
        var id = Guid.NewGuid();

        var entity = new TestEntity(id);

        Assert.Equal(id, entity.Id);
    }

    [Fact]
    public void Constructor_WithEmptyGuid_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new TestEntity(Guid.Empty));
    }

    [Fact]
    public void Entities_WithSameTypeAndId_ShouldBeEqual()
    {
        var id = Guid.NewGuid();

        var first = new TestEntity(id);
        var second = new TestEntity(id);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Entities_WithDifferentIds_ShouldNotBeEqual()
    {
        var first = new TestEntity(Guid.NewGuid());
        var second = new TestEntity(Guid.NewGuid());

        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }

    [Fact]
    public void Entities_WithDifferentTypes_ShouldNotBeEqual()
    {
        var id = Guid.NewGuid();

        var first = new TestEntity(id);
        var second = new AnotherTestEntity(id);

        Assert.NotEqual<Entity<Guid>>(first, second);
    }

    [Fact]
    public void Entity_ComparedWithNull_ShouldNotBeEqual()
    {
        var entity = new TestEntity(Guid.NewGuid());

        Assert.False(entity.Equals(null));
        Assert.False(entity == null);
        Assert.True(entity != null);
    }
    [Fact]
    public void Entity_ComparedWithItself_ShouldBeEqual()
    {
        var entity = new TestEntity(Guid.NewGuid());
        var sameReference = entity;

        Assert.True(entity.Equals(sameReference));
        Assert.True(entity == sameReference);
    }

    [Fact]
    public void EqualEntities_ShouldBehaveCorrectlyInHashSet()
    {
        var id = Guid.NewGuid();

        var entities = new HashSet<TestEntity>
        {
            new(id),
            new(id)
        };

        Assert.Single(entities);
    }
}
