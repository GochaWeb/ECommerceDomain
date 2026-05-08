using ECommerceDomain.Domain.Shared;

namespace ECommerceDomain.Tests.Domain.Shared;

public class MoneyTests
{
    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenAmountIsZeroOrNegative()
    {
        var exception = Assert.Throws<ArgumentException>(() => new Money(0, "USD"));

        Assert.Equal("amount", exception.ParamName);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenCurrencyIsMissing()
    {
        var exception = Assert.Throws<ArgumentException>(() => new Money(10, ""));

        Assert.Equal("currency", exception.ParamName);
    }

    [Fact]
    public void Constructor_ShouldNormalizeCurrencyToUppercase()
    {
        var money = new Money(10, "usd");

        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Constructor_ShouldCreateMoney_WhenInputIsValid()
    {
        var money = new Money(20.50m, "GEL");

        Assert.Equal(20.50m, money.Amount);
        Assert.Equal("GEL", money.Currency);
    }
}
