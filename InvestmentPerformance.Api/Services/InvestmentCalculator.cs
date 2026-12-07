using InvestmentPerformance.Api.Models;
using InvestmentPerformance.Api.DTOs;

namespace InvestmentPerformance.Api.Services;

public static class InvestmentCalculator
{
    public static InvestmentDetailsDto Calculate(
        Investment investment, DateOnly today)
    {
        if (investment.NumberOfShares < 0 ||
            investment.CurrentPrice < 0 ||
            investment.CostBasisPerShare < 0)
        {
            throw new ArgumentException(
                "Shares and prices cannot be negative.");
        }

        if (investment.PurchaseDate > today)
        {
            throw new ArgumentException(
                "Purchase date cannot be in the future.");
        }

        decimal currentValue =
            investment.NumberOfShares * investment.CurrentPrice;

        decimal originalCost =
            investment.NumberOfShares * investment.CostBasisPerShare;

        decimal gainLoss = currentValue - originalCost;

        string term = today > investment.PurchaseDate.AddYears(1)
            ? "Long-Term"
            : "Short-Term";

        return new InvestmentDetailsDto(
            investment.Id,
            investment.Name,
            investment.NumberOfShares,
            investment.CostBasisPerShare,
            currentValue,
            investment.CurrentPrice,
            term,
            gainLoss
        );
    }
}