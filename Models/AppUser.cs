using Microsoft.AspNetCore.Identity;

public class AppUser : IdentityUser
{
  public List<Portfolio> Portfolios { get; set; } = new List<Portfolio> { };

}