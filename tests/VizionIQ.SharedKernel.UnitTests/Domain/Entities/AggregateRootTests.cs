using VizionIQ.SharedKernel.Domain.Entities;
using VizionIQ.SharedKernel.Domain.Events;

namespace VizionIQ.SharedKernel.UnitTests.Domain.Entities;

public sealed class AggregateRootTests
{
    private sealed class TestAggregate(Guid id) : AggregateRoot<Guid>(id)
    {
        public void Raise(IDomainEvent domainEvent)
        {
            RaiseDomainEvent(domainEvent);
        }
    }

    private sealed record TestDomainEvent(
        Guid EventId,
        DateTimeOffset OccurredOnUtc) : IDomainEvent;

    [Fact]
    public void Constructor_ShouldInitializeEmptyDomainEvents()
    {
        var aggregate = new TestAggregate(Guid.NewGuid());

        Assert.Empty(aggregate.DomainEvents);
    }

    [Fact]
    public void RaiseDomainEvent_ShouldAddEvent()
    {
        var aggregate = new TestAggregate(Guid.NewGuid());

        var domainEvent = new TestDomainEvent(
            Guid.NewGuid(),
            DateTimeOffset.UtcNow);

        aggregate.Raise(domainEvent);

        Assert.Single(aggregate.DomainEvents);
        Assert.Contains(domainEvent, aggregate.DomainEvents);
    }

    [Fact]
    public void RaiseDomainEvent_WithNull_ShouldThrowArgumentNullException()
    {
        var aggregate = new TestAggregate(Guid.NewGuid());

        Assert.Throws<ArgumentNullException>(
            () => aggregate.Raise(null!));
    }

    [Fact]
    public void RaiseDomainEvent_MultipleEvents_ShouldPreserveOrder()
    {
        var aggregate = new TestAggregate(Guid.NewGuid());

        var first = new TestDomainEvent(
            Guid.NewGuid(),
            DateTimeOffset.UtcNow);

        var second = new TestDomainEvent(
            Guid.NewGuid(),
            DateTimeOffset.UtcNow);

        aggregate.Raise(first);
        aggregate.Raise(second);

        Assert.Equal(
            new IDomainEvent[] { first, second },
            aggregate.DomainEvents);
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        var aggregate = new TestAggregate(Guid.NewGuid());

        aggregate.Raise(
            new TestDomainEvent(
                Guid.NewGuid(),
                DateTimeOffset.UtcNow));

        aggregate.ClearDomainEvents();

        Assert.Empty(aggregate.DomainEvents);
    }

    [Fact]
    public void DomainEvents_ShouldNotAllowExternalModification()
    {
        var aggregate = new TestAggregate(Guid.NewGuid());

        var domainEvent = new TestDomainEvent(
            Guid.NewGuid(),
            DateTimeOffset.UtcNow);

        aggregate.Raise(domainEvent);

        var events = Assert.IsAssignableFrom<
            ICollection<IDomainEvent>>(aggregate.DomainEvents);

        Assert.Throws<NotSupportedException>(
            () => events.Add(domainEvent));

        Assert.Single(aggregate.DomainEvents);
    }

    [Fact]
    public void ClearDomainEvents_CalledMultipleTimes_ShouldRemainEmpty()
    {
        var aggregate = new TestAggregate(Guid.NewGuid());

        aggregate.ClearDomainEvents();
        aggregate.ClearDomainEvents();

        Assert.Empty(aggregate.DomainEvents);
    }
}