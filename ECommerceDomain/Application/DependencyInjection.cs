using ECommerceDomain.Application.Products.CreateProduct;
using ECommerceDomain.Application.Products.DeleteProduct;
using ECommerceDomain.Application.Products.GetProductById;
using ECommerceDomain.Application.Products.GetProducts;
using ECommerceDomain.Application.Products.UpdateProduct;
using FluentValidation;

namespace ECommerceDomain.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<GetProductByIdHandler>();
        services.AddScoped<GetProductsHandler>();
        services.AddScoped<UpdateProductHandler>();
        services.AddScoped<DeleteProductHandler>();
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }

}
