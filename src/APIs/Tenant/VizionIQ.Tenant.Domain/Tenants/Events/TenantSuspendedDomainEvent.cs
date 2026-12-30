using VizionIQ.Tenant.Domain.Tenants.ValueObjects;
using VizionIQ.SharedKernel.Domain.Events;

namespace VizionIQ.Tenant.Domain.Tenants.Events;

public sealed record TenantSuspendedDomainEvent(
    Guid EventId,
    DateTimeOffset OccurredOnUtc,
    TenantId TenantId) : IDomainEvent;