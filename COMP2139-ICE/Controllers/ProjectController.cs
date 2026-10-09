using COMP2139_ICE.Data;
using COMP2139_ICE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace COMP2139_ICE.Controllers;

// Controller responsible for managing Project CRUD operations in the COMP2139 ICE application.
public class ProjectController : Controller
{
    private readonly ApplicationDbContext _context;
    
    public ProjectController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    // GET: Project/Index - Retrieves and displays all projects.
    [HttpGet]
    public IActionResult Index() 
    {         
        var projects = _context.Projects.ToList();
        
        return View(projects); 
    } 

    // GET: Project/Create - Renders the create project view form.
    [HttpGet]
    public IActionResult Create()
    {
        _context.SaveChanges();
        
        return View();
    }
    
    // POST: Project/Create - Processes new project submission and saves it to the database.
    [HttpPost] 

    [ValidateAntiForgeryToken] 

    public IActionResult Create(Project project) 

    { 

        if (ModelState.IsValid) 

        { 

            // Convert to UTC before saving 

            project.StartDate = ToUtc(project.StartDate); 

            project.EndDate = ToUtc(project.EndDate); 

 

            _context.Projects.Add(project); 

            _context.SaveChanges(); 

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
    [HttpGet]
    public IActionResult Details(int id) 
    {   
        
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
        
        if (project == null)
        {
            return NotFound();
        }
        
        return View(project); 
    }

    // GET: Project/Edit/{id} - Renders the edit view for an existing project.
    [HttpGet]
    public IActionResult Edit(int id)
    {
       var project = _context.Projects.Find(id);

        if (project == null)
        {
            return NotFound();
        }
        
        return View(project);
    }
    
    // POST: Project/Edit/{id} - Updates an existing project in the database.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("ProjectId,Name,Description")] Project project) 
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
                _context.SaveChanges(); 
            } 
            catch (DbUpdateConcurrencyException) 
            { 
                if (!ProjectExists(project.ProjectId)) 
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
    
    private bool ProjectExists(int id) 
    { 
        return _context.Projects.Any(e => e.ProjectId == id); 
    }

    // GET: Project/Delete/{id} - Renders the delete confirmation view for a specific project.
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id);

        if (project == null)
        {
            return NotFound();
        }
        
        return View(project);
    }
    
    // POST: Project/DeleteConfirmed/{id} - Confirms and executes the deletion of a project.
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var project = _context.Projects.Find(id);
        
        if (project != null)
        {   
            _context.Projects.Remove(project);
            _context.SaveChanges();
            
            
            return RedirectToAction("Index");
        }
        
        return NotFound();
    }
}
