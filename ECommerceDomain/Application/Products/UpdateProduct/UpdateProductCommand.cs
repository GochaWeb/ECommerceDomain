namespace ECommerceDomain.Application.Products.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    decimal Amount,
    string Currency,
    int StockQuantity);
