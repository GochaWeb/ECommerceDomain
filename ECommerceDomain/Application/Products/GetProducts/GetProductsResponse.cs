namespace ECommerceDomain.Application.Products.GetProducts;

public sealed record GetProductsResponse(
    IReadOnlyCollection<ProductResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);
