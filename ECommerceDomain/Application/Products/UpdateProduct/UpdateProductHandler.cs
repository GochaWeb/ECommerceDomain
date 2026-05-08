using ECommerceDomain.Application.Abstractions;
using ECommerceDomain.Domain.Products;
using ECommerceDomain.Domain.Shared;

namespace ECommerceDomain.Application.Products.UpdateProduct;

public class UpdateProductHandler
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductResponse?> Handle(
        UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var productId = new ProductId(command.Id);

        var product = await _repository.GetByIdAsync(productId, cancellationToken);

        if (product is null) return null;
        
        var money = new Money(command.Amount, command.Currency);

        product.Rename(command.Name);
        product.ChangePrice(money);
        product.ChangeStockQuantity(command.StockQuantity);

        _repository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProductResponse(
            product.Id.Value,
            product.Name,
            product.Price.Amount,
            product.Price.Currency,
            product.StockQuantity);
    }
}
