public interface IPortfolioRepo
{
  Task<List<Stock>> GetUserPortfolio(AppUser appUser);
  Task<Portfolio> CreateAsync(Portfolio appUser);
  Task<Portfolio> DeleteAsyn(AppUser appUser, string symbol);
}