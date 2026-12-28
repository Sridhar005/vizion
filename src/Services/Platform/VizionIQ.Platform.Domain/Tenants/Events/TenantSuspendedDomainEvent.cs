using VizionIQ.Platform.Domain.Tenants.ValueObjects;
using VizionIQ.SharedKernel.Domain.Events;

namespace VizionIQ.Platform.Domain.Tenants.Events;

public sealed record TenantSuspendedDomainEvent(
    Guid EventId,
    DateTimeOffset OccurredOnUtc,
    TenantId TenantId) : IDomainEvent;