using System.ComponentModel.DataAnnotations;

public class CreateCommentDto
{
  //Validations
  [Required]
  [MinLength(5, ErrorMessage = "Ttile must 5 character")]
  [MaxLength(180, ErrorMessage = "Title is too long.")]
  public string? Title { get; set; }

  //Validations
  [Required]
  [MinLength(5, ErrorMessage = "Content must 5 character")]
  [MaxLength(200, ErrorMessage = "Content is too long.")]
  public string? Content { get; set; }
}