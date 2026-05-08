# Interview Preparation - Day 2-3 Notes

## What We Continued

After Day 1, the project already had:

```text
DDD-style Domain
Application handlers
Repository abstraction
In-memory persistence
Minimal API endpoints
ProblemDetails error handling
```

On Day 2-3 we added:

```text
Unit test basics
EF Core persistence with SQL Server LocalDB
Migrations
Pagination
Paginated response metadata
Swagger/OpenAPI
Read query optimization with AsNoTracking
```

## Test Project

We created an xUnit test project:

```text
ECommerceDomain.Tests
```

Main test idea:

```text
Arrange -> Act -> Assert
```

Example:

```csharp
var exception = Assert.Throws<ArgumentException>(() => new Money(0, "USD"));

Assert.Equal("amount", exception.ParamName);
```

## What To Test

Domain tests focus on business rules.

Money tests:

```text
invalid amount
missing currency
currency normalization
valid creation
```

Product tests:

```text
valid creation
name trimming
missing name
negative stock
change price
null price
rename
change stock
negative stock update
```

Interview answer:

```text
I start testing from the domain because the core business rules live there.
Domain tests are fast, isolated, and do not need API or infrastructure setup.
If the domain behavior is wrong, endpoint tests only prove that the wrong behavior is exposed over HTTP.
```

## Handler Tests

We started `CreateProductHandlerTests` and used fake dependencies.

Why fakes?

```text
I use fakes because I want to test the handler orchestration, not the repository implementation.
The fake lets me verify that AddAsync and SaveChangesAsync were called.
This keeps the test isolated and focused on the use case.
```

We decided to postpone the rest of the tests until the project features are finished.

## EF Core Packages

Installed packages:

```text
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Design
```

## DbContext

Created:

```text
Infrastructure/Persistence/ApplicationDbContext.cs
```

Important shape:

```csharp
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
```

## Product Configuration

Created:

```text
Infrastructure/Persistence/Configurations/ProductConfiguration.cs
```

Important mappings:

```text
ProductId -> Guid conversion
Money -> owned value object
Name max length
PriceAmount decimal(18,2)
PriceCurrency nvarchar(3)
```

Why `OwnsOne` for Money?

```text
Money is a value object, not a separate entity.
It belongs to Product and is stored in the same Products table.
```

## Domain And DB Constraint Alignment

Because EF mapping had:

```csharp
.HasMaxLength(3)
```

we updated `Money` to validate currency length:

```text
Currency must be a 3-letter code.
```

Interview answer:

```text
If the database has a 3-character constraint but the domain allows "EURO", then the domain can create an object that is not actually persistable.
That means the business rule is enforced too late, in the database, instead of in the domain.
By validating currency length in Money, the domain and persistence constraints stay consistent.
```

## EF Repository

Created:

```text
Infrastructure/Persistence/EfProductRepository.cs
```

Important principle:

```text
Repositories return domain entities, not response DTOs.
```

Interview answer:

```text
Repositories should return domain entities, not API or application response DTOs.
DTO mapping belongs in the application layer because responses are use-case output contracts.
This keeps infrastructure independent from API shape.
```

## EF Unit Of Work

Created:

```text
Infrastructure/Persistence/EfUnitOfWork.cs
```

Implementation:

```csharp
public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
{
    return _dbContext.SaveChangesAsync(cancellationToken);
}
```

## appsettings.json

Connection string:

```json
{
  "ConnectionStrings": {
    "Database": "Server=(localdb)\\MSSQLLocalDB;Database=ECommerceDomainDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

Important: JSON must have one root object.

## Infrastructure DI

Changed infrastructure registrations from in-memory to EF:

```csharp
services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("Database");

    options.UseSqlServer(connectionString);
});

services.AddScoped<IProductRepository, EfProductRepository>();
services.AddScoped<IUnitOfWork, EfUnitOfWork>();
```

Interview answer:

```text
The application layer depends on abstractions like IProductRepository and IUnitOfWork, not on a concrete storage implementation.
Both the in-memory repository and EF repository implement the same contracts.
Because of that, I only changed Infrastructure registration, while handlers and endpoints stayed unchanged.
```

## Migrations

Commands used:

```powershell
cd C:\Users\Administrator\source\repos\ECommerceDomain\ECommerceDomain
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Result:

```text
Database: ECommerceDomainDb
Table: Products
Columns:
  Id
  Name
  PriceAmount
  PriceCurrency
  StockQuantity
  CreatedAt
```

## Migration Strategy

Manual migration:

```powershell
dotnet ef database update
```

Auto migration on startup:

```csharp
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}
```

Interview answer:

```text
For local development I may auto-apply migrations on startup, but for production I prefer migrations to be applied by CI/CD or deployment scripts so schema changes are controlled.
```

We chose not to auto-apply migrations in code for now.

## Persistence Smoke Test

Created product through API:

```powershell
$product = Invoke-RestMethod `
  -Uri https://localhost:15429/products `
  -Method Post `
  -ContentType "application/json" `
  -Body '{"name":"Laptop","amount":1299.99,"currency":"usd","stockQuantity":2}'
```

Verified with:

```powershell
Invoke-RestMethod `
  -Uri https://localhost:15429/products `
  -Method Get
```

Then restarted the app and verified the product still existed.

Conclusion:

```text
EF Core + SQL Server persistence works.
Data survives application restart.
```

## Pagination

Changed query:

```csharp
public sealed record GetProductsQuery(int Page, int PageSize);
```

Endpoint default values:

```csharp
var query = new GetProductsQuery(page ?? 1, pageSize ?? 10);
```

Repository contract:

```csharp
Task<IReadOnlyCollection<Product>> GetAllAsync(
    int page,
    int pageSize,
    CancellationToken cancellationToken);
```

EF query:

```csharp
return await _dbContext.Products
    .AsNoTracking()
    .OrderBy(product => product.Name)
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .ToArrayAsync(cancellationToken);
```

## Pagination Validation

Application layer validates pagination:

```csharp
if (query.Page <= 0)
{
    throw new ArgumentException("Page must be greater than zero.", nameof(query.Page));
}

if (query.PageSize <= 0)
{
    throw new ArgumentException("Page size must be greater than zero.", nameof(query.PageSize));
}

if (query.PageSize > 100)
{
    throw new ArgumentException("Page size must not exceed 100.", nameof(query.PageSize));
}
```

Interview answer:

```text
Pagination parameters are use-case input, so the application layer should validate them before calling the repository.
The repository should focus on data access and should receive already valid parameters.
This keeps persistence code simpler and keeps input rules close to the use case.
```

## Paginated Response

Created wrapper:

```csharp
public sealed record GetProductsResponse(
    IReadOnlyCollection<ProductResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);
```

Example response:

```json
{
  "items": [
    {
      "id": "13b9ca98-99d8-487c-9653-06302a40ed36",
      "name": "Laptop",
      "amount": 1299.99,
      "currency": "USD",
      "stockQuantity": 2
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 1
}
```

Why wrapper response?

```text
A wrapper response is better for pagination because it can include metadata together with the items.
If we return only an array, we cannot easily tell the client which page was returned or what page size was used.
It also lets us add fields like totalCount later without breaking the response shape.
```

Why totalCount?

```text
totalCount lets the client know how many items exist in total, not only how many were returned on this page.
This is needed for pagination UI, page count calculation, and navigation controls.
```

## CountAsync

Repository contract:

```csharp
Task<int> CountAsync(CancellationToken cancellationToken);
```

EF implementation:

```csharp
public Task<int> CountAsync(CancellationToken cancellationToken)
{
    return _dbContext.Products.CountAsync(cancellationToken);
}
```

In-memory implementation:

```csharp
public Task<int> CountAsync(CancellationToken cancellationToken)
{
    return Task.FromResult(_products.Count);
}
```

## AsNoTracking

Added to `GetAllAsync`:

```csharp
.AsNoTracking()
```

Interview answer:

```text
I use AsNoTracking for read-only list queries because EF does not need to track those entities, which reduces overhead.
I did not add it to GetByIdAsync because that method is also used by update and delete use cases, where a tracked entity can be useful.
If I wanted to optimize further, I could split read and write repository methods.
```

## Swagger/OpenAPI

Installed:

```text
Swashbuckle.AspNetCore
```

Services:

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
```

Middleware:

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

Swagger URL:

```text
https://localhost:15429/swagger/index.html
```

Endpoint group tag:

```csharp
var group = app.MapGroup("/products")
    .WithTags("Products");
```

Endpoint names:

```text
GET /products          -> GetProducts
GET /products/{id}     -> GetProductById
POST /products         -> CreateProduct
PUT /products/{id}     -> UpdateProduct
DELETE /products/{id}  -> DeleteProduct
```

Swagger response metadata:

```csharp
.Produces<ProductResponse>(StatusCodes.Status200OK)
.Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status404NotFound)
```

Why `.Produces(...)`?

```text
The middleware and endpoints define runtime behavior.
Produces metadata documents that behavior in OpenAPI so Swagger and clients know which status codes and response shapes to expect.
```

If root should redirect to Swagger:

```csharp
app.MapGet("/", () => Results.Redirect("/swagger/index.html"));
```

Health endpoint:

```csharp
app.MapGet("/health", () => "ECommerce API is running");
```

## Swagger Root Note

If Swagger UI is moved to root with:

```csharp
options.RoutePrefix = string.Empty;
```

then the endpoint path must be explicit:

```csharp
options.SwaggerEndpoint("/swagger/v1/swagger.json", "ECommerceDomain v1");
```

Otherwise Swagger may incorrectly look for:

```text
/v1/swagger.json
```

instead of:

```text
/swagger/v1/swagger.json
```

## Current Strong Interview Story

```text
I started with an in-memory implementation behind repository abstractions so I could build the vertical slice quickly.
Then I replaced persistence with EF Core and SQL Server by changing Infrastructure only.
The domain, application handlers, and endpoints did not need to change because they depend on abstractions.

After persistence, I added pagination and a response wrapper with metadata.
I also added validation in the application layer and use middleware to translate validation exceptions into ProblemDetails.

For read-only list queries, I use AsNoTracking to reduce EF Core overhead.
```

## Search / Filter

Added optional search parameter:

```text
GET /products?search=laptop&page=1&pageSize=10
```

Query record:

```csharp
public sealed record GetProductsQuery(
    int Page,
    int PageSize,
    string? Search);
```

Repository contract:

```csharp
Task<IReadOnlyCollection<Product>> GetAllAsync(
    int page,
    int pageSize,
    string? search,
    CancellationToken cancellationToken);

Task<int> CountAsync(string? search, CancellationToken cancellationToken);
```

EF query composition:

```csharp
var query = _dbContext.Products
    .AsNoTracking()
    .AsQueryable();

if (!string.IsNullOrWhiteSpace(search))
{
    var normalizedSearch = search.Trim();

    query = query.Where(product => product.Name.Contains(normalizedSearch));
}
```

Important note:

```text
totalCount must respect the current search/filter.
If search=laptop matches 2 products, totalCount should be 2, not the total number of all products.
Otherwise the client pagination UI will show incorrect page numbers.
```

SQL Server case sensitivity note:

```text
For SQL Server this search is usually case-insensitive depending on collation.
If database-independent behavior is required, case sensitivity should be made explicit or handled with provider-specific functions carefully.
```

## Improved Exception Middleware

Middleware now handles:

```text
ArgumentException -> 400 ProblemDetails
Unexpected Exception -> 500 ProblemDetails + logging
```

Important ordering:

```text
Specific exceptions first, general exceptions last.
```

Final shape:

```csharp
public async Task InvokeAsync(HttpContext context)
{
    try
    {
        await _next(context);
    }
    catch (ArgumentException ex)
    {
        await WriteProblemDetailsAsync(
            context,
            StatusCodes.Status400BadRequest,
            "Bad Request",
            ex.Message);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Unhandled exception occurred.");

        await WriteProblemDetailsAsync(
            context,
            StatusCodes.Status500InternalServerError,
            "Server Error",
            "An unexpected error occurred.");
    }
}
```

Helper:

```csharp
private static Task WriteProblemDetailsAsync(
    HttpContext context,
    int statusCode,
    string title,
    string detail)
{
    context.Response.StatusCode = statusCode;
    context.Response.ContentType = "application/problem+json";

    var problemDetails = new ProblemDetails
    {
        Status = statusCode,
        Title = title,
        Detail = detail
    };

    return context.Response.WriteAsJsonAsync(problemDetails);
}
```

Interview answer:

```text
I catch expected validation errors separately and return 400.
For unexpected exceptions, I log the real exception and return a generic 500 ProblemDetails response so internal details are not leaked.
Specific exceptions must be caught before the base Exception type.
```

## BaseEntity And Soft Delete

Added a base entity for common audit and deletion state:

```csharp
namespace ECommerceDomain.Domain.Common;

public abstract class BaseEntity
{
    public DateTimeOffset CreatedAt { get; protected set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? UpdatedAt { get; protected set; }

    public bool IsDeleted { get; protected set; }

    protected void MarkUpdated()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsDeleted()
    {
        IsDeleted = true;
        MarkUpdated();
    }
}
```

`Product` now inherits from `BaseEntity`:

```csharp
public class Product : BaseEntity
```

Why `protected set`?

```text
protected set lets values be exposed for reading, but restricts mutation to the entity hierarchy.
This protects invariants while still allowing derived entities to update their own audit state.
```

Why soft delete?

```text
Soft delete keeps historical data in the database instead of permanently removing it.
It helps with audit, recovery, reporting, and accidental deletion scenarios.
The API can still behave as if the resource is deleted by filtering out IsDeleted records.
```

EF mapping:

```csharp
builder.Property(product => product.CreatedAt)
    .IsRequired();

builder.Property(product => product.UpdatedAt);

builder.Property(product => product.IsDeleted)
    .IsRequired();
```

EF global query filter:

```csharp
builder.HasQueryFilter(product => !product.IsDeleted);
```

This means normal EF queries automatically exclude soft-deleted products.

Repository delete implementation:

```csharp
public void Delete(Product product)
{
    product.MarkAsDeleted();
    _dbContext.Products.Update(product);
}
```

Application handler stays clean:

```csharp
_repository.Delete(product);
await _unitOfWork.SaveChangesAsync(cancellationToken);
```

Interview answer:

```text
The application calls repository.Delete, but the repository implements it as a soft delete by marking the entity as deleted.
EF global query filters hide deleted products from normal reads.
This keeps API behavior the same while preserving data for audit and recovery.
```

Admin or recovery queries can include deleted records with:

```csharp
_dbContext.Products
    .IgnoreQueryFilters()
    .Where(product => product.IsDeleted);
```

## Next Steps

Recommended next steps:

```text
1. Polish Swagger metadata and endpoint documentation.
2. Add filtering/search by product name.
3. Add integration tests for API endpoints.
4. Finish handler unit tests.
5. Review final architecture and practice interview Q&A.
```
