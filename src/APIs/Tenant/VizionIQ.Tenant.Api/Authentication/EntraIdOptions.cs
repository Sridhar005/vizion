namespace VizionIQ.Platform.Api.Authentication;

public sealed class EntraIdOptions
{
    public const string SectionName = "Authentication:EntraId";

    public string TenantId { get; set; } = string.Empty;

    public string ClientId { get; set; } = string.Empty;
}