# Interview Preparation - Day 1 Notes

## What We Built

Today we built a small E-Commerce Product API with a DDD-style structure.

Implemented endpoints:

```text
POST   /products
GET    /products
GET    /products/{id}
PUT    /products/{id}
DELETE /products/{id}
```

The current implementation uses in-memory persistence, but the structure is ready to replace it with EF Core later.

## Project Structure

```text
Domain/
  Products/
    Product.cs
    ProductId.cs
    IProductRepository.cs
  Shared/
    Money.cs

Application/
  Products/
    ProductResponse.cs
    ProductMappings.cs
    CreateProduct/
    GetProductById/
    GetProducts/
    UpdateProduct/
    DeleteProduct/
  Abstractions/
    IUnitOfWork.cs
  DependencyInjection.cs

Infrastructure/
  Persistence/
    InMemoryProductRepository.cs
    InMemoryUnitOfWork.cs
  DependencyInjection.cs

Api/
  Endpoints/
    ProductEndpoints.cs
  Middleware/
    ExceptionHandlingMiddleware.cs

Program.cs
```

## Main Ideas

### Product Is an Entity

`Product` is a class because it has identity, lifecycle, behavior, and invariants.

Interview answer:

```text
Product is an entity because it has identity and lifecycle.
Two products can have the same name and price, but they are still different products if their Id is different.
Also, Product owns behavior and business rules, so a class fits better than a record.
```

### Money Is a Value Object

`Money` is a record because it is defined by its values: `Amount` and `Currency`.

Interview answer:

```text
Money is a value object because it is defined only by amount and currency.
Two Money instances with the same amount and currency should be equal.
Money also owns its own validation and currency normalization.
```

### ProductId Instead of Guid

We created `ProductId` instead of using raw `Guid`.

Interview answer:

```text
ProductId gives type safety and domain clarity.
OrderId, CustomerId, and ProductId may all use Guid internally, but the compiler prevents mixing them accidentally.
It also keeps Guid.Empty validation in one place.
```

### Constructor Uses Domain Methods

The `Product` constructor calls methods like:

```csharp
Rename(name);
ChangePrice(price);
ChangeStockQuantity(stockQuantity);
```

Interview answer:

```text
I reuse domain behavior inside the constructor so the same invariants are enforced during creation and later updates.
This avoids duplicating or bypassing business rules.
```

### Thin Endpoints

Endpoints only translate HTTP input/output. They do not contain business logic.

Interview answer:

```text
The endpoint should stay thin and only translate HTTP input and output.
The application handler owns the use case orchestration.
The actual business rules live inside the domain objects.
```

## Application Layer

Each use case has a command/query and a handler.

Examples:

```text
CreateProductCommand -> CreateProductHandler
GetProductByIdQuery  -> GetProductByIdHandler
GetProductsQuery     -> GetProductsHandler
UpdateProductCommand -> UpdateProductHandler
DeleteProductCommand -> DeleteProductHandler
```

Handlers orchestrate the use case:

```text
Create value objects
Load or create domain entities
Call domain methods
Use repository
Call unit of work
Return response DTO
```

## Repository And Unit Of Work

`IProductRepository` is an abstraction for working with Products.

`IUnitOfWork` commits all changes for a use case.

Interview answer:

```text
The repository interface describes what the use case needs, not how data is stored.
The implementation belongs in Infrastructure because EF Core, SQL, or in-memory storage are technical details.
Unit of Work represents the transaction boundary and commits all tracked changes together.
```

## API Response Rules

### GET /products Empty List

If there are no products, return `200 OK` with an empty list.

Interview answer:

```text
GET /products represents a collection resource, and the collection exists even if it has no items.
An empty list with 200 OK is a successful response.
404 is more appropriate when a specific resource like /products/{id} does not exist.
```

### GET /products/{id} Not Found

If product does not exist, return `404 NotFound`.

Interview answer:

```text
If a product with that id does not exist, the requested resource was not found.
Returning 200 with null would make the client think the request succeeded with a valid resource representation.
```

### DELETE Success

Successful delete returns `204 NoContent`.

Interview answer:

```text
A successful DELETE means the resource was removed, and there is no representation to return anymore.
204 NoContent communicates success without a response body.
If the resource did not exist, then we return 404.
```

### PUT Route Id Is Source Of Truth

For `PUT /products/{id}`, URL id overrides body id.

Interview answer:

```text
In REST, the URL identifies the resource being updated, so /products/{id} should be the source of truth.
If the body contains a different id, trusting it could update the wrong resource or create ambiguity.
I override the command id from the route to keep the operation explicit and safe.
```

## Error Handling

We added `ExceptionHandlingMiddleware`.

It catches `ArgumentException` and returns `400 BadRequest` with `ProblemDetails`.

Example response:

```json
{
  "title": "Bad Request",
  "status": 400,
  "detail": "Amount must be greater than zero. (Parameter 'amount')"
}
```

Interview answer:

```text
A domain validation failure means the client sent invalid input, so it should be a 400-level response.
500 would incorrectly communicate a server failure.
ProblemDetails gives clients a standard structured error format with status, title, and detail.
```

## Refactors We Did

### ProductResponse

We replaced duplicated response DTOs with one shared:

```text
Application/Products/ProductResponse.cs
```

Interview answer:

```text
All product use cases were returning the same response shape, so separate DTOs created unnecessary duplication.
A shared ProductResponse keeps the contract consistent and makes future changes easier because I only update one type.
```

### ProductMappings

We added:

```text
Application/Products/ProductMappings.cs
```

So handlers can call:

```csharp
product.ToResponse();
```

Interview answer:

```text
The mapping logic was duplicated across multiple handlers.
By moving it into a ToResponse extension, I keep transformation consistent and make future changes in one place.
It also keeps handlers focused on use case orchestration instead of DTO construction details.
```

### Dependency Injection Extensions

We moved service registrations into:

```text
Application/DependencyInjection.cs
Infrastructure/DependencyInjection.cs
```

This cleaned up `Program.cs`.

Interview answer:

```text
Program.cs should focus on application composition and pipeline setup.
Moving registrations into AddApplication and AddInfrastructure keeps startup clean and makes each layer responsible for registering its own services.
```

### ProductEndpoints Extension

We moved product endpoints into:

```text
Api/Endpoints/ProductEndpoints.cs
```

Interview answer:

```text
Program.cs should stay focused on application composition.
Product endpoint definitions are product-specific HTTP concerns, so moving them to ProductEndpoints keeps Program.cs small and the API easier to navigate.
```

## Final Program.cs Shape

```csharp
using ECommerceDomain.Api.Endpoints;
using ECommerceDomain.Api.Middleware;
using ECommerceDomain.Application;
using ECommerceDomain.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapGet("/", () => "ECommerce API is running");
app.MapProductEndpoints();

app.Run();
```

## Important Pipeline Rule

Middleware order matters.

Interview answer:

```text
ASP.NET Core middleware runs in the order it is registered.
The exception handling middleware must wrap endpoint execution, so it has to be registered before endpoints run.
Otherwise exceptions thrown by handlers or endpoints would not be caught and translated into ProblemDetails.
```

## Current Manual Tests

Create product:

```powershell
$product = Invoke-RestMethod `
  -Uri http://localhost:5000/products `
  -Method Post `
  -ContentType "application/json" `
  -Body '{"name":"Monitor","amount":199.99,"currency":"usd","stockQuantity":3}'
```

Get by id:

```powershell
Invoke-RestMethod `
  -Uri "http://localhost:5000/products/$($product.id)" `
  -Method Get
```

Get all:

```powershell
Invoke-RestMethod `
  -Uri http://localhost:5000/products `
  -Method Get
```

Update:

```powershell
Invoke-RestMethod `
  -Uri "http://localhost:5000/products/$($product.id)" `
  -Method Put `
  -ContentType "application/json" `
  -Body '{"id":"00000000-0000-0000-0000-000000000000","name":"Gaming Monitor","amount":249.99,"currency":"eur","stockQuantity":2}'
```

Delete:

```powershell
Invoke-RestMethod `
  -Uri "http://localhost:5000/products/$($product.id)" `
  -Method Delete
```

Invalid POST:

```powershell
try {
  Invoke-RestMethod `
    -Uri http://localhost:5000/products `
    -Method Post `
    -ContentType "application/json" `
    -Body '{"name":"","amount":-1,"currency":"","stockQuantity":-5}'
}
catch {
  $_.Exception.Response.StatusCode.value__
  $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
  $reader.ReadToEnd()
}
```

Expected invalid response:

```text
400
{"title":"Bad Request","status":400,"detail":"..."}
```

## 60-Second Architecture Explanation

```text
I structured this as a small layered application.
The Domain layer contains the Product entity, ProductId, and Money value object, so business rules like valid price, currency normalization, and stock validation live close to the model.

The Application layer contains use-case handlers like CreateProduct, UpdateProduct, GetProductById, and DeleteProduct.
Endpoints stay thin and only translate HTTP requests into commands or queries.

The Infrastructure layer provides repository and unit-of-work implementations.
Right now it is in-memory for live coding speed, but the domain and application depend on abstractions, so EF Core can replace it without changing use cases.

Finally, the API layer wires dependencies, maps endpoints, and has middleware that converts domain validation errors into ProblemDetails responses.
```

## Next Steps For Day 2

Recommended next steps:

```text
1. Add unit tests for Product, Money, and handlers.
2. Add EF Core persistence.
3. Replace in-memory repository with EF repository.
4. Add integration tests for endpoints.
5. Add pagination/filtering for GET /products.
```

Best next step: tests first.

