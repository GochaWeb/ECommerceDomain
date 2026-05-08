using ECommerceDomain.Application.Abstractions;
using ECommerceDomain.Domain.Products;

namespace ECommerceDomain.Application.Products.DeleteProduct;

public class DeleteProductHandler
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public DeleteProductHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var productId = new ProductId(command.Id);

        var product = await _repository.GetByIdAsync(productId, cancellationToken);
        
        if (product is null)
        {
            return false;
        }
 
        _repository.Delete(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
