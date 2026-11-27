using COMP2139_ICE.Data;
using COMP2139_ICE.Areas.ProjectManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace COMP2139_ICE.Areas.ProjectManagement.Controllers;

// Controller responsible for managing Project CRUD operations in the COMP2139 ICE application.

[Area("ProjectManagement")]
[Route("Project")]
public class ProjectController : Controller
{
    private readonly ILogger<ProjectController> _logger;
    private readonly ApplicationDbContext _context;

    public ProjectController(ApplicationDbContext context, ILogger<ProjectController> logger)
    {
        _context = context;
        _logger = logger;
    }
    
    // GET: Project/Index - Retrieves and displays all projects.
    [HttpGet("")]
    public async Task<IActionResult> Index() 
    {         
        var projects = await _context.Projects.ToListAsync();
        
        _logger.LogInformation("Getting all projects");
        return View(projects); 
    } 

    // GET: Project/Create - Renders the create project view form.
    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View();
    }
    
    // POST: Project/Create - Processes new project submission and saves it to the database.
    [HttpPost("Create")] 
    [ValidateAntiForgeryToken] 
    public async Task<IActionResult> Create(Project project) 

    { 

        if (ModelState.IsValid) 

        { 

            // Convert to UTC before saving 

            project.StartDate = ToUtc(project.StartDate); 

            project.EndDate = ToUtc(project.EndDate); 

 

            await _context.Projects.AddAsync(project); 

            await _context.SaveChangesAsync(); 
            
            _logger.LogInformation("Project created");
            return RedirectToAction("Index"); 

        } 

 

        return View(project); 

    } 

 

    private DateTime ToUtc(DateTime input) 

    { 

        if (input.Kind == DateTimeKind.Utc) 

            return input; 

        if (input.Kind == DateTimeKind.Unspecified) 

            return DateTime.SpecifyKind(input, DateTimeKind.Utc); // assume local is already UTC 

        return input.ToUniversalTime(); 

    } 
    
    // GET: Project/Details/{id} - Displays details for a specific project.
    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id) 
    {   
        
        var project = await _context.Projects.FirstOrDefaultAsync(p => p.ProjectId == id);
        
        if (project == null)
        {
            return NotFound();
        }
        
        return View(project); 
    }

    // GET: Project/Edit/{id} - Renders the edit view for an existing project.
    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
       var project = await _context.Projects.FindAsync(id);

        if (project == null)
        {
            return NotFound();
        }
        
        return View(project);
    }
    
    // POST: Project/Edit/{id} - Updates an existing project in the database.
    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ProjectId,Name,Description")] Project project) 
    { 
        if (id != project.ProjectId) 
        { 
            return NotFound(); 
        } 
        
        if(ModelState.IsValid)
        { 
            try 
            { 
                _context.Projects.Update(project); 
                await _context.SaveChangesAsync(); 
            } 
            catch (DbUpdateConcurrencyException) 
            { 
                if (!await ProjectExists(project.ProjectId)) 
                { 
                    return NotFound(); 
                } 
                else 
                { 
                    throw; 
                } 
            } 
            
            return RedirectToAction("Index"); 
        } 
        
        return View(project); 
    } 
    
    private async Task<bool> ProjectExists(int id) 
    { 
        return await _context.Projects.AnyAsync(e => e.ProjectId == id); 
    }

    // GET: Project/Delete/{id} - Renders the delete confirmation view for a specific project.
    [HttpGet("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _context.Projects.FirstOrDefaultAsync(p => p.ProjectId == id);

        if (project == null)
        {
            return NotFound();
        }
        
        return View(project);
    }
    
    // POST: Project/DeleteConfirmed/{id} - Confirms and executes the deletion of a project.
    [HttpPost("DeleteConfirmed/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        
        if (project != null)
        {   
            _context.Projects.Remove(project);
           await _context.SaveChangesAsync();

           _logger.LogInformation("Project deleted");
            return RedirectToAction("Index");
        }
        
        return NotFound();
    }

    [HttpGet("Search/{searchString?}")]
    public async Task<IActionResult> Search(string searchString)
    {
        // Fetch all projects from the database as an IQueryable collection
        // IQueryable allows us to apply filters before executing the database query
        var projectsQuery = _context.Projects.AsQueryable();

        // Check if a search string was provided (avoids null or empty search issues)
        bool searchPerformed = !string.IsNullOrWhiteSpace(searchString);

        if (searchPerformed)
        {
            // Convert searchString to lowercase to make the search case-insensitive
            searchString = searchString.ToLower();

            // Apply filtering: Match project name or description
            // Description is checked for null before calling ToLower() to prevent NullReferenceException
            projectsQuery = projectsQuery.Where(p =>
                p.Name.ToLower().Contains(searchString) ||
                (p.Description != null && p.Description.ToLower().Contains(searchString)));
        }

        // ❗ WHY ASYNC? ❗
        // Asynchronous execution means this method does not block the thread while waiting for the database.
        // Instead of blocking, ASP.NET Core can process other incoming requests while waiting for the result.
        // This improves scalability and application responsiveness.
    
        // Execute the query asynchronously using `ToListAsync()`
        var projects = await projectsQuery.ToListAsync();
    
        // ❗ HOW ASYNC WORKS HERE? ❗
        // `await` releases the current thread while waiting for the query execution to complete.
        // When the database call finishes, execution resumes on this method at this point.

        // Store search metadata for the view
        ViewData["SearchPerformed"] = searchPerformed;
        ViewData["SearchString"] = searchString;

        // Return the filtered list to the Index view (reusing existing UI)
        return View("Index", projects);
    }
}
