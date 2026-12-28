using VizionIQ.Platform.Domain.Tenants.ValueObjects;
using VizionIQ.SharedKernel.Domain.Exceptions;

namespace VizionIQ.Platform.Domain.Tenants.Memberships;

public sealed class TenantMembership
{
    private TenantMembership(
        Guid id,
        TenantId tenantId,
        Guid userId)
    {
        Id = id;
        TenantId = tenantId;
        UserId = userId;
        IsActive = true;
    }

    public Guid Id { get; private set; }

    public TenantId TenantId { get; private set; }

    public Guid UserId { get; private set; }

    public bool IsActive { get; private set; }

    public static TenantMembership Create(
        TenantId tenantId,
        Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException(
                "USER_ID_INVALID",
                "User ID cannot be empty.");
        }

        return new TenantMembership(
            Guid.NewGuid(),
            tenantId,
            userId);
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            throw new DomainException(
                "MEMBERSHIP_ALREADY_INACTIVE",
                "Tenant membership is already inactive.");
        }

        IsActive = false;
    }
}