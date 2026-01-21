
using System.ComponentModel.DataAnnotations.Schema;

[Table("Comments")]
public class Comment
{
  public int Id { get; set; }
  public string? Title { get; set; }
  public string? Content { get; set; }
  public DateTime CreatedOn { get; set; }
  public int? StockId { get; set; }
  //navigation property
  public Stock? Stock { get; set; }
  //one to one relationship
  public string? AppUserId { get; set; }
  public AppUser? AppUser { get; set; }

}