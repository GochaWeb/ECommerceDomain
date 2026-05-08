using ECommerceDomain.Domain.Products;

namespace ECommerceDomain.Infrastructure.Persistence;

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();

    public Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        _products.Add(product);

        return Task.CompletedTask;
    }

    public Task<int> CountAsync(string? search,CancellationToken cancellationToken)
    {
        IEnumerable<Product> query = _products;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normilizedStr = search.Trim();

            query = query.Where(product => product.Name.Contains(normilizedStr, StringComparison.OrdinalIgnoreCase));
        }

        return Task.FromResult(query.Count());
    }

    public void Delete(Product product)
    {
        product.MarkAsDeleted();
    }

    public Task<IReadOnlyCollection<Product>> GetAllAsync(int page,int pageSize,string? search,CancellationToken cancellationToken)
    {
        IEnumerable<Product> query = _products;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normilizedStr = search.Trim();

            query = query.Where(product => product.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        IReadOnlyCollection<Product> products = query
            .OrderBy(product => product.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArray();

        return Task.FromResult(products);
    }

    public Task<Product?> GetByIdAsync(ProductId id, CancellationToken cancellationToken)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);

        return Task.FromResult(product);
    }

    public void Update(Product product)
    {
        
    }
}
