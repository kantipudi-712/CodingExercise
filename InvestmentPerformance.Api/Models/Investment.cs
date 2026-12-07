namespace InvestmentPerformance.Api.Models;

public class Investment
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal NumberOfShares { get; set; }

    public decimal CostBasisPerShare { get; set; }

    public decimal CurrentPrice { get; set; }

    public DateOnly PurchaseDate { get; set; }
}