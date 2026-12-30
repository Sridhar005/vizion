using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using VizionIQ.Tenant.Api.MultiTenancy;
using VizionIQ.Tenant.Domain.Tenants;
using VizionIQ.Tenant.Domain.Tenants.ValueObjects;
using VizionIQ.Tenant.Infrastructure.Persistence;

namespace VizionIQ.Tenant.Api.Authorization.TenantAccess;

public sealed class TenantAccessAuthorizationHandler(
    IHttpContextAccessor httpContextAccessor,
    PlatformDbContext dbContext,
    CurrentTenant currentTenant)
    : AuthorizationHandler<TenantAccessRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        TenantAccessRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        var httpContext = httpContextAccessor.HttpContext;

        if (httpContext is null)
        {
            return;
        }

        var cancellationToken =
            httpContext.RequestAborted;

        // Validate the authenticated user's Entra ID object ID.
        var userIdValue =
            context.User.FindFirst("oid")?.Value;

        if (!Guid.TryParse(userIdValue, out var userId) ||
            userId == Guid.Empty)
        {
            return;
        }

        // The requested tenant must be explicitly identified.
        var tenantIdValue =
            httpContext.Request.Headers["X-Tenant-Id"].ToString();

        if (!Guid.TryParse(tenantIdValue, out var tenantGuid) ||
            tenantGuid == Guid.Empty)
        {
            return;
        }

        var tenantId = TenantId.From(tenantGuid);

        // Verify that the user has an active membership.
        var hasAccess = await dbContext.TenantMemberships
            .AsNoTracking()
            .AnyAsync(
                membership =>
                    membership.TenantId == tenantId &&
                    membership.UserId == userId &&
                    membership.IsActive,
                cancellationToken);

        if (!hasAccess)
        {
            return;
        }

        // Suspended or nonexistent tenants must be denied.
        var isTenantActive = await dbContext.Tenants
            .AsNoTracking()
            .AnyAsync(
                tenant =>
                    tenant.Id == tenantId &&
                    tenant.Status == TenantStatus.Active,
                cancellationToken);

        if (!isTenantActive)
        {
            return;
        }

        // Resolve tenant context only after authorization succeeds.
        currentTenant.SetTenant(tenantId);

        context.Succeed(requirement);
    }
}