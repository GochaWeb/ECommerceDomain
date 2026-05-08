using ECommerceDomain.Application.Abstractions;
using ECommerceDomain.Domain.Products;
using ECommerceDomain.Domain.Shared;
using FluentValidation;

namespace ECommerceDomain.Application.Products.CreateProduct;

public class CreateProductHandler 
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductRepository _productRepository;
    private readonly IValidator<CreateProductCommand> _validator;

    public CreateProductHandler(IUnitOfWork unitOfWork, IProductRepository productRepository, IValidator<CreateProductCommand> validator)
    {
        _unitOfWork = unitOfWork;
        _productRepository = productRepository;
        _validator = validator;
    }

    public async Task<ProductResponse> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var money = new Money(command.Amount, command.Currency);
        var product = new Product(command.Name, money, command.StockQuantity);
        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product.ToResponse();
    }
}
