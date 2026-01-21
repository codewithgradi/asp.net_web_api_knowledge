using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class CommentRepository : ICommentRepository
{

  private readonly ApplicationDbContext _context;
  public CommentRepository(ApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<Comment> CreateCommentAsync(Comment commentModel)
  {
    await _context.Comments.AddAsync(commentModel);
    await _context.SaveChangesAsync();
    return commentModel;
  }

  public async Task<Comment?> DeleteAsync(int id)
  {
    var comment = await _context.Comments.FirstOrDefaultAsync(x => x.Id == id);
    if (comment == null) return null;
    _context.Remove(comment);
    await _context.SaveChangesAsync();
    return comment;
  }

  public async Task<List<Comment>> GetAllAsync()
  {
    return await _context.Comments.Include(c => c.AppUser)
    .ToListAsync();
  }
  public async Task<Comment?> GetByIdAsync(int id)
  {
    var comment = await _context.Comments.Include(c => c.AppUser)
    .FirstOrDefaultAsync(c => c.Id == id);

    if (comment == null) return null;
    return comment;
  }

  public async Task<Comment?> UpdateAsync(int id, Comment commentModel)
  {
    var comment = await _context.Comments.FindAsync(id);
    if (comment == null) return null;
    comment.Title = commentModel.Title;
    comment.Content = commentModel.Content;
    await _context.SaveChangesAsync();
    return comment;
  }
}