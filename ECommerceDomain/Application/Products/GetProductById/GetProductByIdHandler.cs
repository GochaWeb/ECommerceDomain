using ECommerceDomain.Domain.Common;
using ECommerceDomain.Domain.Products;

namespace ECommerceDomain.Application.Products.GetProductById;

public class GetProductByIdHandler
{
    private readonly IProductRepository _repository;

    public GetProductByIdHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var productId = new ProductId(query.Id);
        var product = await _repository.GetByIdAsync(productId, cancellationToken);
        
        if (product is null)
        {
            return Result<ProductResponse>.Failure(Error.NotFound("Product was not found"));
        }

        return Result<ProductResponse>.Success(product.ToResponse());
    }
}
