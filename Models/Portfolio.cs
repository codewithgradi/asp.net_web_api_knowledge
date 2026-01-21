using System.ComponentModel.DataAnnotations.Schema;

[Table("Portfolios")]

public class Portfolio
{
  public string? AppUserId { get; set; }
  public string? StockId { get; set; }

  //navigation property for me as dev not needed often
  public AppUser? AppUser { get; set; }
  public Stock? Stock { get; set; }
}