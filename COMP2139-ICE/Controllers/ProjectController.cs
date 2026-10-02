using Microsoft.AspNetCore.Mvc;
using COMP2139_ICE.Models;

namespace COMP2139_ICE.Controllers;


public class ProjectController : Controller
{
    // Displays a list of all projects.
    [HttpGet]
    public IActionResult Index()
    {
        // Creates a list of sample projects.
        var projects = new List<Project>()
        {
            // Adds a sample project to the list.
            new Project { ProjectId = 1, Name = "Project 1", Description = "First Project" },
        
            // Feel free to add more projects here
        };

        // Passes the project list to the Index view.
        return View(projects);
    }

// Displays the Create Project form.
    [HttpGet]
    public IActionResult Create()
    {
        // Returns the Create view.
        return View();
    }

// Handles the submission of the Create Project form.
    [HttpPost]
    public IActionResult Create(Project project)
    {
        // Redirects the user back to the project list.
        return RedirectToAction("Index");
    }

// Displays the details of a specific project.
    [HttpGet]
    public IActionResult Details(int id)
    {
        // Creates a project using the provided ID.
        var project = new Project
        {
            ProjectId = id,
            Name = "Project " + id,
            Description = "Details of Project " + id
        };

        // Passes the project details to the Details view.
        return View(project);
    }
}