using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using VizionIQ.Platform.Api.MultiTenancy;
using VizionIQ.Platform.Domain.Tenants.ValueObjects;
using VizionIQ.Platform.Infrastructure.Persistence;

namespace VizionIQ.Platform.Api.Authorization.TenantAccess;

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
            return;

        var httpContext = httpContextAccessor.HttpContext;

        if (httpContext is null)
            return;

        // Only accept a valid Entra ID object identifier.
        var userIdValue = context.User.FindFirst("oid")?.Value;

        if (!Guid.TryParse(userIdValue, out var userId) ||
            userId == Guid.Empty)
            return;

        // Requested tenant must be explicitly supplied.
        var tenantIdValue =
            httpContext.Request.Headers["X-Tenant-Id"].ToString();

        if (!Guid.TryParse(tenantIdValue, out var tenantGuid) ||
            tenantGuid == Guid.Empty)
            return;

        var tenantId = TenantId.From(tenantGuid);

        var hasAccess = await dbContext.TenantMemberships
            .AsNoTracking()
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.UserId == userId &&
                x.IsActive);

        if (!hasAccess)
            return;

        currentTenant.SetTenant(tenantId);

        context.Succeed(requirement);
    }
}