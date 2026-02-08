using FluentAssertions;
using RiskEngine.Domain.Exceptions;
using RiskEngine.Domain.ValueObjects;

namespace RiskEngine.Domain.Tests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Create_ShouldSetAmountAndCurrency()
    {
        var money = Money.Create(100.50m, Currency.USD);

        money.Amount.Should().Be(100.50m);
        money.Currency.Should().Be(Currency.USD);
    }

    [Fact]
    public void USD_FactoryMethod_ShouldCreateUsdMoney()
    {
        var money = Money.USD(250m);

        money.Amount.Should().Be(250m);
        money.Currency.Should().Be(Currency.USD);
    }

    [Fact]
    public void EUR_FactoryMethod_ShouldCreateEurMoney()
    {
        var money = Money.EUR(100m);

        money.Currency.Should().Be(Currency.EUR);
    }

    [Fact]
    public void Zero_ShouldReturnZeroAmount()
    {
        var money = Money.Zero(Currency.GBP);

        money.Amount.Should().Be(0m);
        money.IsZero.Should().BeTrue();
    }

    [Fact]
    public void Add_SameCurrency_ShouldReturnSum()
    {
        var a = Money.USD(100m);
        var b = Money.USD(50m);

        var result = a + b;

        result.Amount.Should().Be(150m);
        result.Currency.Should().Be(Currency.USD);
    }

    [Fact]
    public void Add_DifferentCurrency_ShouldThrow()
    {
        var usd = Money.USD(100m);
        var eur = Money.EUR(50m);

        var act = () => usd + eur;

        act.Should().Throw<InvalidMoneyOperationException>();
    }

    [Fact]
    public void Subtract_SameCurrency_ShouldReturnDifference()
    {
        var a = Money.USD(100m);
        var b = Money.USD(30m);

        var result = a - b;

        result.Amount.Should().Be(70m);
    }

    [Fact]
    public void Multiply_ShouldScaleAmount()
    {
        var money = Money.USD(100m);

        var result = money * 1.5m;

        result.Amount.Should().Be(150m);
        result.Currency.Should().Be(Currency.USD);
    }

    [Fact]
    public void Multiply_FactorOnLeft_ShouldWork()
    {
        var money = Money.USD(100m);

        var result = 2m * money;

        result.Amount.Should().Be(200m);
    }

    [Fact]
    public void Negate_ShouldReturnNegativeAmount()
    {
        var money = Money.USD(100m);

        var result = -money;

        result.Amount.Should().Be(-100m);
        result.IsNegative.Should().BeTrue();
    }

    [Fact]
    public void Abs_ShouldReturnAbsoluteValue()
    {
        var money = Money.USD(-75m);

        var result = money.Abs();

        result.Amount.Should().Be(75m);
        result.IsPositive.Should().BeTrue();
    }

    [Fact]
    public void Equality_SameAmountAndCurrency_ShouldBeEqual()
    {
        var a = Money.USD(100m);
        var b = Money.USD(100m);

        a.Should().Be(b);
        (a == b).Should().BeTrue();
    }

    [Fact]
    public void Equality_DifferentAmount_ShouldNotBeEqual()
    {
        var a = Money.USD(100m);
        var b = Money.USD(200m);

        a.Should().NotBe(b);
        (a != b).Should().BeTrue();
    }

    [Fact]
    public void Equality_DifferentCurrency_ShouldNotBeEqual()
    {
        var a = Money.USD(100m);
        var b = Money.EUR(100m);

        a.Should().NotBe(b);
    }

    [Fact]
    public void CompareTo_ShouldOrderByAmount()
    {
        var small = Money.USD(50m);
        var large = Money.USD(200m);

        (small < large).Should().BeTrue();
        (large > small).Should().BeTrue();
        (small >= small).Should().BeTrue();
        (small <= large).Should().BeTrue();
    }

    [Fact]
    public void ToString_ShouldContainAmountAndCurrency()
    {
        var money = Money.USD(100m);

        money.ToString().Should().Contain("100").And.Contain("USD");
    }
}
