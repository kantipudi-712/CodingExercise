using InvestmentPerformance.Api.Models;
using InvestmentPerformance.Api.Services;
using Xunit;

namespace InvestmentPerformance.Tests;

public class InvestmentCalculatorTests
{
    private Investment CreateInvestment()
    {
        return new Investment
        {
            Id = 101,
            UserId = 1,
            Name = "Test Stock",
            NumberOfShares = 100,
            CostBasisPerShare = 150,
            CurrentPrice = 180,
            PurchaseDate = new DateOnly(2025, 1, 1)
        };
    }

    [Fact]
    public void CurrentValue_IsCalculatedCorrectly()
    {
        var investment = CreateInvestment();

        var result = InvestmentCalculator.Calculate(
            investment, new DateOnly(2026, 2, 1));

        Assert.Equal(18000m, result.CurrentValue);
    }

    [Fact]
    public void Gain_IsCalculatedCorrectly()
    {
        var investment = CreateInvestment();

        var result = InvestmentCalculator.Calculate(
            investment, new DateOnly(2026, 2, 1));

        Assert.Equal(3000m, result.TotalGainLoss);
    }

    [Fact]
    public void Loss_IsCalculatedCorrectly()
    {
        var investment = CreateInvestment();
        investment.CurrentPrice = 120;

        var result = InvestmentCalculator.Calculate(
            investment, new DateOnly(2026, 2, 1));

        Assert.Equal(-3000m, result.TotalGainLoss);
    }

    [Fact]
    public void NoGainOrLoss_IsCalculatedCorrectly()
    {
        var investment = CreateInvestment();
        investment.CurrentPrice = 150;

        var result = InvestmentCalculator.Calculate(
            investment, new DateOnly(2026, 2, 1));

        Assert.Equal(0m, result.TotalGainLoss);
    }

    [Theory]
    [InlineData(2025, 12, 31, "Short-Term")]
    [InlineData(2026, 1, 1, "Short-Term")]
    [InlineData(2026, 1, 2, "Long-Term")]
    public void Term_IsCalculatedCorrectly(
        int year, int month, int day, string expected)
    {
        var investment = CreateInvestment();

        var result = InvestmentCalculator.Calculate(
            investment, new DateOnly(year, month, day));

        Assert.Equal(expected, result.Term);
    }

    [Fact]
    public void FractionalShares_AreSupported()
    {
        var investment = CreateInvestment();
        investment.NumberOfShares = 2.5m;

        var result = InvestmentCalculator.Calculate(
            investment, new DateOnly(2026, 2, 1));

        Assert.Equal(450m, result.CurrentValue);
        Assert.Equal(75m, result.TotalGainLoss);
    }

    [Fact]
    public void NegativeShares_ThrowsException()
    {
        var investment = CreateInvestment();
        investment.NumberOfShares = -10;

        Assert.Throws<ArgumentException>(() =>
            InvestmentCalculator.Calculate(
                investment, new DateOnly(2026, 2, 1)));
    }

    [Fact]
    public void FuturePurchaseDate_ThrowsException()
    {
        var investment = CreateInvestment();

        Assert.Throws<ArgumentException>(() =>
            InvestmentCalculator.Calculate(
                investment, new DateOnly(2024, 1, 1)));
    }
}