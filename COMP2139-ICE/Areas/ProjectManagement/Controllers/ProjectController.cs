using COMP2139_ICE.Data;
using COMP2139_ICE.Areas.ProjectManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
namespace COMP2139_ICE.Areas.ProjectManagement.Controllers;

// Controller responsible for managing Project CRUD operations in the COMP2139 ICE application.

[Area("ProjectManagement")]
[Route("[area]/[controller]/[action]/{id:int?}")]
// Lab 11 - Part 4.2: only Admin and Manager can access projects
[Authorize(Roles = "Admin,Manager")]
public class ProjectController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProjectController> _logger;
    private readonly IMemoryCache _cache;

    // Initializes a new instance of the ProjectController class with the given database context.
    public ProjectController(ApplicationDbContext context, ILogger<ProjectController> logger, IMemoryCache cache)
    {
        // Assign the injected database context to the private field
        _context = context;
        _logger = logger;
        _cache = cache; 
    }
    
    // GET: Project/Index - Retrieves and displays all projects.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Retrieve all project records asynchronously
        var projects = await _context.Projects.ToListAsync();

        // Pass the list of projects to the Index view
        _logger.LogInformation("Displaying {Count} projects", projects.Count);
        return View(projects);
    }


    // GET: Project/Create - Renders the create project view form.
    [HttpGet]
    public IActionResult Create()
    {
        // Return the empty creation form view to the client
        return View();
    }
    
    // POST: Project/Create - Processes new project submission and saves it to the database.
   
   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project project)
    {
        if (ModelState.IsValid)
        {
            // Convert dates to UTC before saving
            project.StartDate = ToUtc(project.StartDate);
            project.EndDate = ToUtc(project.EndDate);

            // Add the new project asynchronously
            await _context.Projects.AddAsync(project);

            // Save the project to the database asynchronously
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created project {ProjectId}", project.ProjectId);
            // Redirect to Index after successful creation
            return RedirectToAction("Index");
        }

        // Return the form if validation fails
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
   
    // GET: Project/Details/{id} - Displays details for a specific project.
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        // Query the database asynchronously for the project matching the ID
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.ProjectId == id);

        // Return a 404 Not Found result if the project does not exist
        if (project == null)
        {
            return NotFound();
        }

        // Pass the found project model to the Details view
        return View(project);
    }


    // GET: Project/Edit/{id} - Renders the edit view for an existing project.
   
    // GET: Project/Edit/{id} - Displays the edit form for a specific project.
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        // Retrieve the project asynchronously using its primary key
        var project = await _context.Projects.FindAsync(id);

        // Return 404 if the project does not exist
        if (project == null)
        {
            return NotFound();
        }

        // Pass the project to the Edit view
        return View(project);
    }

    
    // Lab4 - Part3 - #2 
    // POST: Project/Edit/{id} - Updates an existing project in the database.
   
    // Lab4 - Part3 - #2
    // POST: Project/Edit/{id} - Updates an existing project in the database.
   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("ProjectId,Name,Description,StartDate,EndDate,Status")] Project project)
    {
        // Verify that the route ID matches the project ID
        if (id != project.ProjectId)
        {
            return NotFound();
        }

        // Find the existing project asynchronously
        var existingProject = await _context.Projects.FindAsync(id);

        if (existingProject == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            // Update only the editable fields
            existingProject.Name = project.Name;
            existingProject.Description = project.Description;
            existingProject.StartDate = ToUtc(project.StartDate);
            existingProject.EndDate = ToUtc(project.EndDate);
            existingProject.Status = project.Status;

            try
            {
                // Save changes asynchronously
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Check whether the project still exists
                bool projectExists = await _context.Projects
                    .AnyAsync(p => p.ProjectId == id);

                if (!projectExists)
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(project);
    }



    // Helper method to check if a project exists in the database by its ID.

    
    // Lab 6 - Project Search Functionality
// Custom route for search functionality
// Accessible at /Projects/Search/{searchString?}

    [HttpGet]
    public async Task<IActionResult> Search(string searchString)
    {
        var projectsQuery = _context.Projects.AsQueryable();
        bool searchPerformed = !string.IsNullOrWhiteSpace(searchString);

        if (searchPerformed)
        {
            searchString = searchString.ToLower(); 
            projectsQuery = projectsQuery.Where(p => p.Name.ToLower().Contains(searchString) || (p.Description != null && p.Description.ToLower().Contains(searchString)));
        }
        var projects = await projectsQuery.ToListAsync();
        ViewData["SearchPerformed"] = searchPerformed;
        ViewData["SearchString"] = searchString;
        return View("Index", projects);
    }
    

    // GET: Project/Delete/{id} - Renders the delete confirmation view for a specific project.
   
    // GET: Project/Delete/{id} - Displays a confirmation page before deleting a project.
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        // Retrieve the project asynchronously from the database
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.ProjectId == id);

        // Return 404 if the project does not exist
        if (project == null)
        {
            return NotFound();
        }

        // Pass the project to the Delete confirmation view
        return View(project);
    }

    
    // POST: Project/DeleteConfirmed/{id} - Confirms and executes the deletion of a project.
   
    // POST: Project/DeleteConfirmed/{id} - Confirms and executes the deletion of a project.
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        // Find the project record asynchronously by ID
        var project = await _context.Projects.FindAsync(id);

        // If found, remove it from the context and save database changes
        if (project != null)
        {
            // Remove the project entity from the database context
            _context.Projects.Remove(project);

            // Save the deletion asynchronously
            await _context.SaveChangesAsync();

            _cache.Remove($"project-comments:{id}");
            _logger.LogInformation("Deleted project {ProjectId}", id);
            // Redirect back to Index after successful deletion
            return RedirectToAction("Index");
        }

        // Return NotFound if project was not found
        return NotFound();
    }

}
