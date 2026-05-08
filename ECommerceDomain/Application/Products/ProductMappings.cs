using ECommerceDomain.Domain.Products;

namespace ECommerceDomain.Application.Products;

public static class ProductMappings
{
    public static ProductResponse ToResponse(this Product product)
    {
        return new ProductResponse(
            product.Id.Value,
            product.Name,
            product.Price.Amount,
            product.Price.Currency,
            product.StockQuantity);
    }
}
