using VizionIQ.SharedKernel.Domain.ValueObjects;

namespace VizionIQ.SharedKernel.UnitTests.Domain.ValueObjects;

public sealed class ValueObjectTests
{
    private sealed class TestLocation(
        decimal latitude,
        decimal longitude) : ValueObject
    {
        public decimal Latitude { get; } = latitude;
        public decimal Longitude { get; } = longitude;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Latitude;
            yield return Longitude;
        }
    }

    private sealed class TestCoordinates(
        decimal latitude,
        decimal longitude) : ValueObject
    {
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return latitude;
            yield return longitude;
        }
    }

    [Fact]
    public void ValueObjects_WithSameValues_ShouldBeEqual()
    {
        var first = new TestLocation(17.3850m, 78.4867m);
        var second = new TestLocation(17.3850m, 78.4867m);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.False(first != second);
    }

    [Fact]
    public void ValueObjects_WithDifferentValues_ShouldNotBeEqual()
    {
        var first = new TestLocation(17.3850m, 78.4867m);
        var second = new TestLocation(18.5204m, 73.8567m);

        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }

    [Fact]
    public void ValueObjects_WithDifferentTypes_ShouldNotBeEqual()
    {
        ValueObject first = new TestLocation(17.3850m, 78.4867m);
        ValueObject second = new TestCoordinates(17.3850m, 78.4867m);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void ValueObjects_WithSameValues_ShouldHaveSameHashCode()
    {
        var first = new TestLocation(17.3850m, 78.4867m);
        var second = new TestLocation(17.3850m, 78.4867m);

        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void ValueObjects_ShouldWorkCorrectlyInHashSet()
    {
        var values = new HashSet<TestLocation>
        {
            new(17.3850m, 78.4867m),
            new(17.3850m, 78.4867m),
            new(18.5204m, 73.8567m)
        };

        Assert.Equal(2, values.Count);
    }

    [Fact]
    public void ValueObject_ComparedWithNull_ShouldNotBeEqual()
    {
        var location = new TestLocation(17.3850m, 78.4867m);

        Assert.False(location.Equals(null));
        Assert.False(location == null);
        Assert.True(location != null);
    }

    [Fact]
    public void ValueObject_ComparedWithSameReference_ShouldBeEqual()
    {
        var location = new TestLocation(17.3850m, 78.4867m);
        var sameReference = location;

        Assert.True(location.Equals(sameReference));
        Assert.True(location == sameReference);
    }

    [Fact]
    public void ValueObjects_WithReversedComponents_ShouldNotBeEqual()
    {
        var first = new TestLocation(17.3850m, 78.4867m);
        var second = new TestLocation(78.4867m, 17.3850m);

        Assert.NotEqual(first, second);
    }
}
