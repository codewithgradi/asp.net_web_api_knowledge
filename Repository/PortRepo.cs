using System.ComponentModel;
using Microsoft.EntityFrameworkCore;

public class PortRepo : IPortfolioRepo
{
  private readonly ApplicationDbContext _context;
  public PortRepo(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<Portfolio> CreateAsync(Portfolio portfolio)
  {
    await _context.Portfolios.AddAsync(portfolio);
    await _context.SaveChangesAsync();
    return portfolio;
  }

  public async Task<Portfolio> DeleteAsyn(AppUser appUser, string symbol)
  {
    var portfolioModel = await _context.Portfolios
    .FirstOrDefaultAsync
    (
      x => x.AppUserId == appUser.Id
    &&
    x.Stock.Symbol.ToLower() == symbol);
    if (portfolioModel == null) return null;
    _context.Remove(portfolioModel);
    await _context.SaveChangesAsync();
    return portfolioModel;
  }

  public async Task<List<Stock>> GetUserPortfolio(AppUser appUser)
  {
    return await _context.Portfolios
    .Where(u => u.AppUserId == appUser.Id)
    .Select(stock => new Stock
    {
      Id = Convert.ToInt32(stock.StockId),
      Symbol = stock.Stock.Symbol,
      CompanyName = stock.Stock.CompanyName,
      Purchase = stock.Stock.Purchase,
      LastDiv = stock.Stock.LastDiv,
      Industry = stock.Stock.Industry,
      MarketCap = stock.Stock.MarketCap
    }).ToListAsync();
  }
}