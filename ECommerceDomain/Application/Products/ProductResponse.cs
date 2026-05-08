namespace ECommerceDomain.Application.Products;

public sealed record ProductResponse(
    Guid Id,
    string Name,
    decimal Amount,
    string Currency,
    int StockQuantity);
