using ECommerceDomain.Application.Abstractions;
using ECommerceDomain.Application.Products.CreateProduct;
using ECommerceDomain.Domain.Products;

namespace ECommerceDomain.Tests.Application.Products.CreateProduct;

public class CreateProductHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateProductAndSaveChanges_WhenCommandIsValid()
    {
        var repository = new FakeProductRepository();
        var unitOfWork = new FakeUnitOfWork();
        var validator = new CreateProductCommandValidator();
        var handler = new CreateProductHandler(unitOfWork, repository, validator);

        var command = new CreateProductCommand("Keyboard", 100, "usd", 10);
        var response = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(repository.AddedProduct);
        Assert.True(unitOfWork.SaveChangesCalled);

        Assert.Equal("Keyboard", response.Name);
        Assert.Equal(100, response.Amount);
        Assert.Equal("USD", response.Currency);
        Assert.Equal(10, response.StockQuantity);
        Assert.NotEqual(Guid.Empty, response.Id);
    }
    private sealed class FakeProductRepository : IProductRepository
    {
        public Product? AddedProduct { get; private set; }
        public Task AddAsync(Product product, CancellationToken cancellationToken)
        {
            AddedProduct = product;

            return Task.CompletedTask;
        }

        public Task<int> CountAsync(string? search,CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public void Delete(Product product)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyCollection<Product>> GetAllAsync(int page,int pageSize,string? search,CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<Product?> GetByIdAsync(ProductId id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public void Update(Product product)
        {
            throw new NotImplementedException();
        }
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public bool SaveChangesCalled { get; private set; }
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveChangesCalled = true;

            return Task.FromResult(1);
        }
    }
}
