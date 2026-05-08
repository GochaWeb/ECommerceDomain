namespace ECommerceDomain.Application.Products.CreateProduct;

public sealed record CreateProductCommand(string Name, decimal Amount, string Currency, int StockQuantity);

