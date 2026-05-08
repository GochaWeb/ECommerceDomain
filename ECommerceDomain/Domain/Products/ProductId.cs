namespace ECommerceDomain.Domain.Products;

public sealed record ProductId
{
    public Guid Value { get;}

    public ProductId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Produc Id must not be empty", nameof(value));
        }
        Value = value;
    }

    public static ProductId New()
    {
        return new ProductId(Guid.NewGuid());
    }
}
