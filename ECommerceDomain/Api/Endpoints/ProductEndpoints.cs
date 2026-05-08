using ECommerceDomain.Application.Products;
using ECommerceDomain.Application.Products.CreateProduct;
using ECommerceDomain.Application.Products.DeleteProduct;
using ECommerceDomain.Application.Products.GetProductById;
using ECommerceDomain.Application.Products.GetProducts;
using ECommerceDomain.Application.Products.UpdateProduct;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceDomain.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products")
            .WithTags("Products");

        group.MapGet("/", async (int? page,int? pageSize,string? search,GetProductsHandler handler, CancellationToken cancellationToken) =>
        {
            var query = new GetProductsQuery(page ?? 1, pageSize ?? 10, search);
            var response = await handler.Handle(query, cancellationToken);

            return Results.Ok(response);
        })
            .WithName("GetProducts")
            .Produces<GetProductsResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:guid}", async (Guid id, GetProductByIdHandler handler, CancellationToken cancellationToken) =>
        {
            var result = await handler.Handle(new GetProductByIdQuery(id), cancellationToken);

            if (result.IsFailure)
            {
                return Results.NotFound(result.Error);
            }

            return Results.Ok(result.Value);
        })
            .WithName("GetProductById")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        group.MapPost("/", async (CreateProductCommand command, CreateProductHandler handler, CancellationToken cancellationToken) =>
        {
            var response = await handler.Handle(command, cancellationToken);

            return Results.Created($"/products/{response.Id}", response);
        })
            .WithName("CreateProduct")
            .Produces<ProductResponse>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:guid}", async (Guid id, UpdateProductCommand command, UpdateProductHandler handler, CancellationToken cancellationToken) =>
        {
            var updateCommand = command with { Id = id };

            var response = await handler.Handle(updateCommand, cancellationToken);

            if (response is null)
            {
                return Results.NotFound();
            }


            return Results.Ok(response);
        })
            .WithName("UpdateProduct")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        group.MapDelete("/{id:guid}", async (Guid id, DeleteProductHandler handler, CancellationToken cancellationToken) =>
        {
            var deleted = await handler.Handle(new DeleteProductCommand(id), cancellationToken);

            if (!deleted)
            {
                return Results.NotFound();
            }

            return Results.NoContent();
        })
            .WithName("DeleteProduct")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

}
