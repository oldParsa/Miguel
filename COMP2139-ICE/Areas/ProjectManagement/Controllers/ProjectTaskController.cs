using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using COMP2139_ICE.Data;     
using COMP2139_ICE.Areas.ProjectManagement.Models;

namespace COMP2139_ICE.Areas.ProjectManagement.Controllers;

[Area("ProjectManagement")]
[Route("[area]/[controller]")]
public class ProjectTaskController : Controller
{
    /// <summary>
    /// Database context used to access application data.
    /// </summary>
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProjectTaskController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProjectTaskController"/> class.
    /// </summary>
    /// <param name="context">Application database context.</param>
    public ProjectTaskController(ApplicationDbContext context, ILogger<ProjectTaskController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Displays all tasks that belong to a specific project.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <returns>A list of project tasks.</returns>
   
    /// <summary>
    /// Displays all tasks that belong to a specific project.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <returns>A list of project tasks.</returns>
    [HttpGet("Index/{projectId:int?}")]
    public async Task<IActionResult> Index(int projectId)
    {
        // Retrieve tasks for the selected project asynchronously
        var tasks = await _context.ProjectTasks
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

        // Store the project ID for use in the view
        ViewBag.ProjectId = projectId;

        // Pass the task list to the Index view
        _logger.LogInformation("Displaying {Count} tasks for project {ProjectId}", tasks.Count, projectId);
        return View(tasks);
    }


    /// <summary>
    /// Displays the details of a selected project task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <returns>The task details view.</returns>
    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var task = await _context.ProjectTasks
                           .Include(t => t.Project)
                           .FirstOrDefaultAsync(t => t.ProjectTaskId == id);

        if (task == null)
        {
            return NotFound();
        }

        return View(task);
    }

    /// <summary>
    /// Displays the Create Task form.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <returns>The Create view.</returns>
    
    
    [HttpGet("Create/{projectId:int}")]
    public async Task<IActionResult> Create(int projectId)
    {
        var project = await _context.Projects.FindAsync(projectId);
        if (project == null)
        {
            return NotFound();
        }
        var task = new ProjectTask
        {
            ProjectId = projectId,
            Title = string.Empty,
            Description = string.Empty
        };

        return View(task);
    }

    /// <summary>
    /// Creates a new project task.
    /// </summary>
    /// <param name="task">The task to create.</param>
    /// <returns>Redirects to the task list if successful.</returns>
    [HttpPost("Create/{projectId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title", "Description", "ProjectId")] ProjectTask task)
    {
        
        ViewBag.ProjectId = task.ProjectId;
        if (!await _context.Projects.AnyAsync(p => p.ProjectId == task.ProjectId))
        {
            return NotFound();
        } 
        if (ModelState.IsValid)
        {
            await _context.ProjectTasks.AddAsync(task);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Created task {TaskId}", task.ProjectTaskId);

            return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
        }

        ViewBag.Projects = new SelectList(
            await _context.Projects.AsNoTracking().ToListAsync(),
            "ProjectId",
            "Name",
            task.ProjectId);

        return View(task);
    }

    /// <summary>
    /// Displays the Edit Task form.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <returns>The Edit view.</returns>
    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _context.ProjectTasks
                           .Include(t => t.Project)
                           .FirstOrDefaultAsync(t => t.ProjectTaskId == id);

        if (task == null)
        {
            return NotFound();
        }

        ViewBag.Projects = new SelectList(
            await _context.Projects.AsNoTracking().ToListAsync(),
            "ProjectId",
            "Name",
            task.ProjectId);

        return View(task);
    }

    /// <summary>
    /// Updates an existing project task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="task">The updated task information.</param>
    /// <returns>Redirects to the task list if successful.</returns>
    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("ProjectTaskId", "Title", "Description", "ProjectId")] ProjectTask task)
    {
        if (id != task.ProjectTaskId || !await _context.ProjectTasks.AnyAsync(t => t.ProjectTaskId == id))
        {
            return NotFound();
        }

        if (!await _context.Projects.AnyAsync(p => p.ProjectId == task.ProjectId))
            ModelState.AddModelError(nameof(task.ProjectId), "Select an existing project.");

        if (ModelState.IsValid)
        {
            _context.ProjectTasks.Update(task);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
        }

        ViewBag.Projects = new SelectList(
            await _context.Projects.AsNoTracking().ToListAsync(),
            "ProjectId",
            "Name",
            task.ProjectId);

        return View(task);
    }
    [HttpGet("Search")]
    public async Task<IActionResult> Search(int? projectId, string searchString)
    {
        var taskQuery = _context.ProjectTasks.AsQueryable();
        bool searchPerformed = !string.IsNullOrWhiteSpace(searchString);

        if (projectId.HasValue)
        {
            taskQuery = taskQuery.Where(
                t => t.ProjectId == projectId.Value
            );
        }
        if (searchPerformed)
        {
            searchString = searchString.ToLower();
            taskQuery = taskQuery.Where(t => t.Title.ToLower().Contains(searchString) || (t.Description != null && t.Description.ToLower().Contains(searchString))
            );
        }

        var tasks = await taskQuery.ToListAsync();
        ViewBag.ProjectId = projectId;
        ViewData["SearchPerformed"] = searchPerformed;
        ViewData["SearchString"] = searchString;
        return View("Index", tasks);
    }

    /// <summary>
    /// Displays the Delete confirmation page.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <returns>The Delete confirmation view.</returns>
    [HttpGet("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _context.ProjectTasks
                           .Include(t => t.Project)
                           .FirstOrDefaultAsync(t => t.ProjectTaskId == id);

        if (task == null)
        {
            return NotFound();
        }

        return View(task);
    }

    /// <summary>
    /// Deletes the selected project task.
    /// </summary>
    /// <param name="projectTaskId">The task identifier.</param>
    /// <returns>Redirects to the task list if successful.</returns>
    [HttpPost("DeleteConfirmed/{projectTaskId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int projectTaskId)
    {
        var task = await _context.ProjectTasks.FindAsync(projectTaskId);

        if (task == null)
        {
            return NotFound();
        }

        _context.ProjectTasks.Remove(task);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted task {TaskId}", projectTaskId);

        return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
    }
}