using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Route("api/comment")]
[ApiController]
public class CommentController : ControllerBase
{
  private readonly ICommentRepository _commentRepo;
  private readonly IStockRepository _stockRepo;
  private readonly UserManager<AppUser> _userManager;
  public CommentController(
    ICommentRepository commentRepo,
      UserManager<AppUser> userManager,
     IStockRepository stockRepo)
  {
    _commentRepo = commentRepo;
    _stockRepo = stockRepo;
    _userManager = userManager;
  }

  [HttpGet]
  public async Task<IActionResult> GetAllAsync()
  {
    if (!ModelState.IsValid) return BadRequest(ModelState);
    var comments = await _commentRepo.GetAllAsync();
    var commentDto = comments.Select(s => s.ToCommentDto());
    return Ok(commentDto);
  }

  [HttpGet("{id:int}")]
  public async Task<IActionResult> GetByIdAsyn([FromRoute] int id)
  {
    if (!ModelState.IsValid) return BadRequest(ModelState);
    var comment = await _commentRepo.GetByIdAsync(id);
    if (comment == null) return NotFound();
    return Ok(comment.ToCommentDto());
  }

  [HttpPost("{stockId:int}")]
  public async Task<IActionResult> Create([FromRoute] int stockId, CreateCommentDto commentDto)
  {
    if (!ModelState.IsValid) return BadRequest(ModelState);

    if (!await _stockRepo.StockExists(stockId))
    {
      return BadRequest("Stock does not exist");
    }
    var userName = User.GetUsername();
    var appUser = await _userManager.FindByNameAsync(userName);

    var commentModel = commentDto.ToCommentFromCreate(stockId);
    commentModel.AppUserId = appUser.Id;
    await _commentRepo.CreateCommentAsync(commentModel);
    return CreatedAtAction(
    nameof(GetByIdAsyn),
    new { id = commentModel.Id },
    commentModel.ToCommentDto()
    );
  }
  [HttpPut]
  [Route("{id:int}")]
  public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateCommentRequestDto updateDto)
  {
    if (!ModelState.IsValid) return BadRequest(ModelState);
    var comment = await _commentRepo.UpdateAsync(id, updateDto.ToCommentFromUpdate());
    if (comment == null) return NotFound("Comment not found");
    return Ok(comment.ToCommentDto());
  }

  [HttpDelete]
  [Route("{id:int}")]
  public async Task<IActionResult> Delete([FromRoute] int id)
  {
    if (!ModelState.IsValid) return BadRequest(ModelState);
    var comment = await _commentRepo.DeleteAsync(id);
    if (comment == null) return NotFound("No comment found.");
    return Ok(comment);
  }

}