using ECommerceDomain.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace ECommerceDomain.Infrastructure.Persistence;

public class EfProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _dbContext;

    public EfProductRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        await _dbContext.Products.AddAsync(product, cancellationToken);
    }

    public Task<int> CountAsync(string? search,CancellationToken cancellationToken)
    {
        var query = _dbContext.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normilizedStr = search.Trim();
            query = query.Where(product => product.Name.Contains(normilizedStr));
        }

        return query.CountAsync(cancellationToken);
    }

    public void Delete(Product product)
    {
        product.MarkAsDeleted();
        _dbContext.Products.Update(product);
    }

    public async Task<IReadOnlyCollection<Product>> GetAllAsync(int page,int pageSize,string? search,CancellationToken cancellationToken)
    {
        var query = _dbContext.Products
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normilizedStr = search.Trim();

            query = query.Where(product => product.Name.Contains(normilizedStr)); 
        }

        return await query
            .OrderBy(product => product.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(ProductId id, CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
    }

    public void Update(Product product)
    {
        _dbContext.Products.Update(product);
    }
}
