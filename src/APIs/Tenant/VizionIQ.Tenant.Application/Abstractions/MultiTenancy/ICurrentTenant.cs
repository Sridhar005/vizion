using VizionIQ.Tenant.Domain.Tenants.ValueObjects;

namespace VizionIQ.Tenant.Application.Abstractions.MultiTenancy;

public interface ICurrentTenant
{
    TenantId? TenantId { get; }

    bool IsResolved { get; }
}