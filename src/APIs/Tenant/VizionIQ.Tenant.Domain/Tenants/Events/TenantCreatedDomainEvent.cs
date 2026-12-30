using VizionIQ.Tenant.Domain.Tenants.ValueObjects;
using VizionIQ.SharedKernel.Domain.Events;

namespace VizionIQ.Tenant.Domain.Tenants.Events;

public sealed record TenantCreatedDomainEvent(
    Guid EventId,
    DateTimeOffset OccurredOnUtc,
    TenantId TenantId,
    string Name) : IDomainEvent;