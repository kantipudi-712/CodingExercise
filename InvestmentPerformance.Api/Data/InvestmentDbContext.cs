using Microsoft.EntityFrameworkCore;
using InvestmentPerformance.Api.Models;

namespace InvestmentPerformance.Api.Data;

public class InvestmentDbContext : DbContext
{
    public InvestmentDbContext(
        DbContextOptions<InvestmentDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Investment> Investments => Set<Investment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Investment>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId);

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "John" },
            new User { Id = 2, Name = "David" },
            new User { Id = 3, Name = "James" }
        );

        modelBuilder.Entity<Investment>().HasData(
            new Investment
            {
                Id = 101,
                UserId = 1,
                Name = "Apple Stock",
                NumberOfShares = 100,
                CostBasisPerShare = 150,
                CurrentPrice = 180,
                PurchaseDate = new DateOnly(2024, 1, 10)
            },
            new Investment
            {
                Id = 102,
                UserId = 1,
                Name = "Microsoft Stock",
                NumberOfShares = 50,
                CostBasisPerShare = 400,
                CurrentPrice = 380,
                PurchaseDate = new DateOnly(2026, 1, 15)
            },
            new Investment
            {
                Id = 103,
                UserId = 1,
                Name = "Government Bond",
                NumberOfShares = 20,
                CostBasisPerShare = 100,
                CurrentPrice = 105,
                PurchaseDate = new DateOnly(2025, 2, 10)
            },
            new Investment
            {
                Id = 104,
                UserId = 2,
                Name = "Index Mutual Fund",
                NumberOfShares = 25.5m,
                CostBasisPerShare = 100,
                CurrentPrice = 120,
                PurchaseDate = new DateOnly(2025, 1, 10)
            }
        );
    }
}