using VizionIQ.Platform.Domain.Tenants.ValueObjects;

namespace VizionIQ.Platform.Application.Abstractions.MultiTenancy;

public interface ICurrentTenant
{
    TenantId? TenantId { get; }

    bool IsResolved { get; }
}