namespace InvestmentPerformance.Api.DTOs;

public record InvestmentSummaryDto(
    int InvestmentId,
    string Name
);

public record InvestmentDetailsDto(
    int InvestmentId,
    string Name,
    decimal NumberOfShares,
    decimal CostBasisPerShare,
    decimal CurrentValue,
    decimal CurrentPrice,
    string Term,
    decimal TotalGainLoss
);