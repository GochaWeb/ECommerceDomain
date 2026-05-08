namespace ECommerceDomain.Domain.Products;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(ProductId id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Product>> GetAllAsync(int page,int pageSize,string? search,CancellationToken cancellationToken);
    Task AddAsync(Product product, CancellationToken cancellationToken);
    Task<int> CountAsync(string? search,CancellationToken cancellationToken);
    void Update(Product product);
    void Delete(Product product);
}