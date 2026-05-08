using ECommerceDomain.Domain.Products;
using ECommerceDomain.Domain.Shared;

namespace ECommerceDomain.Tests.Domain.Products;

public class ProductTests
{
    [Fact]
    public void Constructor_ShouldCreateProduct_WhenInputIsValid()
    {
        var price = new Money(100, "usd");
        var product = new Product("Keyboard", price, 10);

        Assert.NotEqual(Guid.Empty, product.Id.Value);
        Assert.Equal("Keyboard", product.Name);
        Assert.Equal(price, product.Price);
        Assert.Equal(10, product.StockQuantity);
        Assert.True(product.CreatedAt <= DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Constructor_ShouldTrimName_WhenNameHasWhitespace()
    {
        var product = new Product("  Keyboard  ", new Money(100, "USD"), 10);

        Assert.Equal("Keyboard", product.Name);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenNameIsMissing()
    {
        var exception = Assert.Throws<ArgumentException>(() => new Product("", new Money(100, "USD"), 10));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenStockQuantityIsNegative()
    {
        var exception = Assert.Throws<ArgumentException>(() => new Product("Keyboard", new Money(100, "USD"), -1));
        Assert.Equal("stockQuantity", exception.ParamName);
    }

    [Fact]
    public void ChangePrice_ShouldUpdatePrice_WhenPriceIsValid()
    {
        var product = new Product("  Keyboard  ", new Money(100, "USD"), 10);
        var newPrice = new Money(120, "EUR");

        product.ChangePrice(newPrice);

        Assert.Equal(newPrice, product.Price);
    }

    [Fact]
    public void ChangePrice_ShouldThrowArgumentNullException_WhenPriceIsNull()
    {
        var product = new Product("  Keyboard  ", new Money(100, "USD"), 10);

        var exception = Assert.Throws<ArgumentNullException>(() => product.ChangePrice(null!));

        Assert.Equal("price", exception.ParamName);
    }

    [Fact]
    public void Rename_ShouldTrimAndUpdateName_WhenNameIsValid()
    {
        var product = new Product("Keyboard", new Money(100, "USD"), 10);
        product.Rename("  Mechanical Keyboard  ");

        Assert.Equal("Mechanical Keyboard", product.Name);
    }

    [Fact]
    public void ChangeStockQuantity_ShouldUpdateStockQuantity_WhenValueIsValid()
    {
        var product = new Product("Keyboard", new Money(100, "USD"), 10);
        product.ChangeStockQuantity(15);

        Assert.Equal(15, product.StockQuantity);
    }

    [Fact]
    public void ChangeStockQuantity_ShouldThrowArgumentException_WhenValueIsNegative()
    {
        var product = new Product("Keyboard", new Money(100, "USD"), 10);
        var exception = Assert.Throws<ArgumentException>(() => product.ChangeStockQuantity(-1));

        Assert.Equal("stockQuantity", exception.ParamName);
    }
}
