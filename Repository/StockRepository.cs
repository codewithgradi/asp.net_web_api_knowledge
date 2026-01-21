using Microsoft.EntityFrameworkCore;

public class StockRepository : IStockRepository
{
  private readonly ApplicationDbContext _context;
  //ctor for contructor;
  public StockRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<Stock> CreateAync(Stock stockModel)
  {
    await _context.Stocks.AddAsync(stockModel);
    await _context.SaveChangesAsync();
    return stockModel;
  }

  public async Task<Stock> DeleteByIdAsync(int id)
  {
    var stockModel = await _context.Stocks.FirstOrDefaultAsync(
      x => x.Id == id);
    if (stockModel == null) return null;
    _context.Stocks.Remove(stockModel);
    await _context.SaveChangesAsync();
    return stockModel;
  }

  //to implement code below put ctrl+.
  public async Task<List<Stock>> GetAllAsync(QueryObject query)
  {
    var stocks = _context.Stocks
    .Include(c => c.Comments)
    //query filter
    .AsQueryable();
    if (!string.
    IsNullOrWhiteSpace(
      query.CompanyName))
    {
      stocks = stocks
      .Where(s => s.CompanyName.
      Contains(query.CompanyName));
    }
    if (!string.IsNullOrWhiteSpace(query.Symbol))
    {
      stocks = stocks.Where(x => x.Symbol
      .Contains(query.Symbol));
    }
    //sorting
    if (!string.IsNullOrWhiteSpace(query.SortBy))
    {
      if (query.SortBy.Equals("Symbol",
      StringComparison
      .OrdinalIgnoreCase))
      {
        stocks = query.IsDescending
        ? stocks.OrderByDescending(s => s.Symbol)
         : stocks.OrderBy(s => s.Symbol);
      }
    }
    //pagination
    var skipNumber = (query.PageNumber - 1)
    * query.PageSize;


    return await stocks
    .Skip(skipNumber)
    .Take(query.PageSize)
    .ToListAsync();
  }

  public async Task<Stock> GetByIdAsync(int id)
  {
    var stock = await _context.Stocks
    .Include(c => c.Comments)
    .ThenInclude(a => a.AppUser)
    .FirstOrDefaultAsync(i => i.Id == id);

    if (stock == null) return null;
    return stock;
  }

  public async Task<Stock>? GetBySymbolAsync(string symbol)
  {
    return await _context
    .Stocks
    .FirstOrDefaultAsync(x => x.Symbol == symbol);
  }

  public async Task<bool> StockExists(int id)
  {
    return await _context.Stocks.AnyAsync(x => x.Id == id);
  }

  public async Task<Stock> UpdateAync(int id, UpdateStockRequestDto stockDto)
  {
    var stockModel = await _context.Stocks.FirstOrDefaultAsync(x => x.Id == id);

    if (stockModel == null) return null;

    stockModel.Symbol = stockDto.Symbol;
    stockModel.CompanyName = stockDto.CompanyName;
    stockModel.Purchase = stockDto.Purchase;
    stockModel.LastDiv = stockDto.LastDiv;
    stockModel.Industry = stockDto.Industry;
    stockModel.MarketCap = stockDto.MarketCap;

    await _context.SaveChangesAsync();
    return stockModel;
  }
}