using Bai3.Data;
using Bai3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bai3.Controllers;

[ApiController]
[Route("api/posts")]
public class PostsController : ControllerBase
{
    private readonly BlogContext _context;

    public PostsController(BlogContext context)
    {
        _context = context;
    }

    // GET: api/posts
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Post>>> GetPosts()
    {
        var posts = await _context.Posts.ToListAsync();
        return Ok(posts);
    }

    // GET: api/posts/{id}/comments
    [HttpGet("{id}/comments")]
    public async Task<ActionResult<IEnumerable<Comment>>> GetComments(int id)
    {
        var post = await _context.Posts
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
        {
            return NotFound($"Không tìm thấy bài viết với Id = {id}.");
        }

        return Ok(post.Comments);
    }

    // POST: api/posts/{id}/comments
    [HttpPost("{id}/comments")]
    public async Task<ActionResult<Comment>> AddComment(int id, Comment comment)
    {
        var post = await _context.Posts
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
        {
            return NotFound($"Không tìm thấy bài viết với Id = {id}.");
        }

        if (string.IsNullOrWhiteSpace(comment.Author))
        {
            return BadRequest("Tên tác giả không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(comment.Text))
        {
            return BadRequest("Nội dung comment không được để trống.");
        }

        post.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetComments), new { id = post.Id }, comment);
    }
}
