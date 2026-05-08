using ECommerceDomain.Domain.Common;
using ECommerceDomain.Domain.Shared;

namespace ECommerceDomain.Domain.Products;

public class Product : BaseEntity
{
    public ProductId Id { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public Money Price { get; private set; } = default!;
    public int StockQuantity { get; private set; }
    

    private Product()
    {
    }

    public Product(string name, Money price, int stockQuantity)
    {
        Id = ProductId.New();
        Rename(name);
        ChangePrice(price);
        ChangeStockQuantity(stockQuantity);
        
    }

    public void ChangePrice(Money price)
    {
        Price = price is null ? throw new ArgumentNullException(nameof(price)) : price;
        MarkUpdated();
    }

    public void ChangeStockQuantity(int stockQuantity)
    {
        if (stockQuantity < 0) throw new ArgumentException("Quantity must be zero or greater", nameof(stockQuantity));
        StockQuantity = stockQuantity;
        MarkUpdated();
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name must not be null or whitespace", nameof(name));
        Name = name.Trim();
        MarkUpdated();
    }
}

