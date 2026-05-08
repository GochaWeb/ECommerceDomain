namespace ECommerceDomain.Application.Products.GetProducts;

public sealed record GetProductsQuery(int Page, int PageSize, string? search);
