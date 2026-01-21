using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Route("api/portfolio")]
[ApiController]
public class PortfolioController : ControllerBase
{
  private readonly UserManager<AppUser> _userManager;
  private readonly IStockRepository _stockrepo;
  private readonly IPortfolioRepo _portRepo;
  public PortfolioController(
   UserManager<AppUser> userManager,
   IStockRepository stockRepository,
    IPortfolioRepo portfolioRepo
   )
  {
    _userManager = userManager;
    _stockrepo = stockRepository;
    _portRepo = portfolioRepo;
  }
  [HttpGet]
  [Authorize]
  public async Task<IActionResult> GetUserPort()
  {
    var username = User.GetUsername();
    var appUser = await _userManager.FindByEmailAsync(username);
    var userPortfolio = await _portRepo.GetUserPortfolio(appUser);
    return Ok(userPortfolio);

  }
  [HttpPost]
  [Authorize]
  public async Task<IActionResult> AddPort(string symbol)
  {
    var userName = User.GetUsername();
    var user = await _userManager.FindByEmailAsync(userName);
    var stock = await _stockrepo.GetBySymbolAsync(symbol);
    if (stock == null) return BadRequest("Stock not found");
    var userPortfolio = await _portRepo.GetUserPortfolio(user);
    if (userPortfolio.Any(x => x.Symbol.ToLower() == symbol.ToLower())) return BadRequest("Can not add same stock");
    var portfolioModel = new Portfolio
    {
      StockId = stock.Id.ToString(),
      AppUserId = user.Id.ToString()
    };
    await _portRepo.CreateAsync(portfolioModel);
    if (portfolioModel == null) return StatusCode(500, "Could not create");
    else return Created();
  }

  [HttpDelete]
  [Authorize]
  public async Task<IActionResult> DeletePort(string symbol)
  {
    var userName = User.GetUsername();
    var appUser = await _userManager.FindByNameAsync(userName);
    var userPortfolio = await _portRepo.GetUserPortfolio(appUser);
    var filteredStock = userPortfolio.Where(x => x.Symbol.ToLower() == symbol.ToLower()).ToList();
    if (filteredStock.Count == 1)
    {
      await _portRepo.DeleteAsyn(appUser, symbol);
    }
    else return BadRequest("Stock not in your portfolio");
    return Ok();
  }
}