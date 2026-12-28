namespace VizionIQ.Platform.Domain.Tenants.ValueObjects;

public readonly record struct TenantId
{
    public Guid Value { get; }

    public TenantId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant ID cannot be empty.",
                nameof(value));
        }

        Value = value;
    }

    public static TenantId New()
    {
        return new TenantId(Guid.NewGuid());
    }

    public static TenantId From(Guid value)
    {
        return new TenantId(value);
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}