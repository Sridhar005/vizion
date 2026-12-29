using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace VizionIQ.Platform.Api.Authentication;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddPlatformAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(
            EntraIdOptions.SectionName);

        services.Configure<EntraIdOptions>(section);

        var tenantId = section["TenantId"];
        var clientId = section["ClientId"];

        Guid.TryParse(tenantId, out var parsedTenantId);
        Guid.TryParse(clientId, out var parsedClientId);

        var isConfigured =
            parsedTenantId != Guid.Empty &&
            parsedClientId != Guid.Empty;

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.RequireHttpsMetadata = true;

                if (isConfigured)
                {
                    options.Authority =
                        $"https://login.microsoftonline.com/{parsedTenantId:D}/v2.0";

                    options.Audience = parsedClientId.ToString("D");
                }

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        RequireSignedTokens = true,
                        RequireExpirationTime = true,
                        RoleClaimType = "roles",
                        ClockSkew = TimeSpan.FromMinutes(2)
                    };
            });

        services.AddAuthorization();

        return services;
    }
}