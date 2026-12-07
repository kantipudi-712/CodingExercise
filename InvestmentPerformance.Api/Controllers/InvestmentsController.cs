using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InvestmentPerformance.Api.Data;
using InvestmentPerformance.Api.DTOs;
using InvestmentPerformance.Api.Services;

namespace InvestmentPerformance.Api.Controllers;

[ApiController]
[Route("api/users/{userId:int}/investments")]
public class InvestmentsController : ControllerBase
{
    private readonly InvestmentDbContext _context;
    private readonly ILogger<InvestmentsController> _logger;

    public InvestmentsController(
        InvestmentDbContext context,
        ILogger<InvestmentsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetInvestments(int userId)
    {
        if (userId <= 0)
            return BadRequest("Invalid user ID.");

        _logger.LogInformation(
            "Fetching investments for user {UserId}", userId);

        var userExists = await _context.Users
            .AnyAsync(x => x.Id == userId);

        if (!userExists)
            return NotFound("User not found.");

        var investments = await _context.Investments
            .AsNoTracking()
            .Where(x => x.UserId == userId &&
                        x.NumberOfShares > 0)
            .OrderBy(x => x.Id)
            .Select(x => new InvestmentSummaryDto(
                x.Id, x.Name))
            .ToListAsync();

        return Ok(investments);
    }

    [HttpGet("{investmentId:int}")]
    public async Task<IActionResult> GetInvestmentDetails(
        int userId, int investmentId)
    {
        if (userId <= 0 || investmentId <= 0)
            return BadRequest("Invalid user or investment ID.");

        _logger.LogInformation(
            "Fetching investment {InvestmentId} for user {UserId}",
            investmentId, userId);

        var investment = await _context.Investments
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.Id == investmentId &&
                x.NumberOfShares > 0);

        if (investment == null)
            return NotFound("Investment not found.");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var result = InvestmentCalculator.Calculate(
            investment, today);

        return Ok(result);
    }
}