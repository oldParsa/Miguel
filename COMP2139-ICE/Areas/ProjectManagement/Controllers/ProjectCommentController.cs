using COMP2139_ICE.Areas.ProjectManagement.Models; // Namespace for models specific to the ProjectManagement area
using COMP2139_ICE.Data; // Namespace for database context
using Microsoft.AspNetCore.Mvc; // Namespace for ASP.NET Core MVC features
using Microsoft.EntityFrameworkCore; // Namespace for Entity Framework Core functionalities
using Microsoft.Extensions.Caching.Memory;
using System.ComponentModel.DataAnnotations;

namespace COMP2139_ICE.Areas.ProjectManagement.Controllers;

[Area("ProjectManagement")]
[Route("[area]/[controller]/[action]")]
public class ProjectCommentController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ProjectCommentController> _logger;

    public ProjectCommentController(ApplicationDbContext context, IMemoryCache cache,
        ILogger<ProjectCommentController> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }

    private static string CacheKey(int projectId) => $"project-comments:{projectId}";

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetComment(int projectId)
    {
        if (!await _context.Projects.AnyAsync(p => p.ProjectId == projectId))
            return NotFound();

        var key = CacheKey(projectId);
        if (!_cache.TryGetValue(key, out List<CommentResult>? comments))
        {
            comments = await _context.ProjectComments.AsNoTracking()
                .Where(c => c.ProjectId == projectId)
                .OrderBy(c => c.CreatedDate).ThenBy(c => c.CommentId)
                .Select(c => new CommentResult(c.CommentId, c.Content, c.CreatedDate))
                .ToListAsync();
            _cache.Set(key, comments, TimeSpan.FromSeconds(30));
            _logger.LogInformation("Loaded comments from database for project {ProjectId}", projectId);
        }
        else
        {
            _logger.LogInformation("Comments cache hit for project {ProjectId}", projectId);
        }
        return Json(comments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(CommentInput input)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(input.Content))
            return BadRequest(new { message = "Enter a valid comment (maximum 2000 characters)." });
        if (!await _context.Projects.AnyAsync(p => p.ProjectId == input.ProjectId))
            return NotFound();

        var comment = new ProjectComment
        {
            ProjectId = input.ProjectId,
            Content = input.Content.Trim(),
            CreatedDate = DateTime.UtcNow
        };
        await _context.ProjectComments.AddAsync(comment);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Unable to save comment for project {ProjectId}", input.ProjectId);
            return StatusCode(500, new { message = "Unable to save the comment." });
        }
        _cache.Remove(CacheKey(input.ProjectId));
        _logger.LogInformation("Added comment {CommentId} to project {ProjectId}", comment.CommentId, input.ProjectId);
        return Json(new CommentResult(comment.CommentId, comment.Content, comment.CreatedDate));
    }

    public sealed record CommentResult(int CommentId, string Content, DateTime CreatedDate);
    public sealed class CommentInput
    {
        public int ProjectId { get; set; }
        [Required, StringLength(2000)]
        public string Content { get; set; } = string.Empty;
    }
}