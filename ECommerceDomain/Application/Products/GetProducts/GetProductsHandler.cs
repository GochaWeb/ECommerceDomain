using ECommerceDomain.Domain.Products;

namespace ECommerceDomain.Application.Products.GetProducts;

public class GetProductsHandler
{
    private readonly IProductRepository _repository;

    public GetProductsHandler(IProductRepository repository)
    {
        _repository = repository;      
    }

    public async Task<GetProductsResponse> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        if (query.Page <= 0)
        {
            throw new ArgumentException("Page must be greater than zero.", nameof(query.Page));
        }

        if (query.PageSize <= 0)
        {
            throw new ArgumentException("Page size must be greater than zero.", nameof(query.PageSize));
        }

        if (query.PageSize > 100)
        {
            throw new ArgumentException("Page size must not exceed 100.", nameof(query.PageSize));
        }


        var products = await _repository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.search,
            cancellationToken);

        var totalCount = await _repository.CountAsync(query.search,cancellationToken); 

        var items = products
            .Select(product => product.ToResponse())
            .ToArray();

        return new GetProductsResponse(
            items,
            query.Page,
            query.PageSize,
            totalCount);

        
    }
}
