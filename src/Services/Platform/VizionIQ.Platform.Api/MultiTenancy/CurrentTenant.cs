using VizionIQ.Platform.Application.Abstractions.MultiTenancy;
using VizionIQ.Platform.Domain.Tenants.ValueObjects;

namespace VizionIQ.Platform.Api.MultiTenancy;

public sealed class CurrentTenant : ICurrentTenant
{
    public TenantId? TenantId { get; private set; }

    public bool IsResolved => TenantId.HasValue;

    public void SetTenant(TenantId tenantId)
    {
        if (IsResolved)
        {
            throw new InvalidOperationException(
                "Tenant context has already been resolved.");
        }

        TenantId = tenantId;
    }
}