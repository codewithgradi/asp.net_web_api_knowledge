public interface IStockRepository
{
  Task<List<Stock>> GetAllAsync(QueryObject query);
  Task<Stock> GetByIdAsync(int id);
  Task<Stock> CreateAync(Stock stockModel);
  Task<Stock> UpdateAync(int id, UpdateStockRequestDto stockDto);
  Task<Stock> DeleteByIdAsync(int id);
  Task<bool> StockExists(int id);
  Task<Stock>? GetBySymbolAsync(string symbol);

}