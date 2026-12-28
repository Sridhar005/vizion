using Microsoft.AspNetCore.Authorization;
using VizionIQ.Platform.Api.Authorization.TenantAccess;

namespace VizionIQ.Platform.Api.Authorization;

public static class PlatformAuthorizationPolicies
{
    public const string PlatformAdmin = "PlatformAdmin";

    public const string TenantAdmin = "TenantAdmin";

    public const string TenantMember = "TenantMember";

    public const string Viewer = "Viewer";

    public static IServiceCollection AddPlatformAuthorization(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(
                PlatformAdmin,
                policy => policy.RequireRole("PlatformAdmin"));

            options.AddPolicy(
                TenantAdmin,
                policy => policy.RequireRole("TenantAdmin"));

                options.AddPolicy(
    TenantMember,
    policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(
            new TenantAccessRequirement());
    });

            options.AddPolicy(
                Viewer,
                policy => policy.RequireRole("Viewer"));
        });

        return services;
    }
}