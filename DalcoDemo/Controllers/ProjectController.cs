using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using DalcoDemo.Models;
using DalcoDemo.Dtos;
using DalcoDemo.Data;

namespace DalcoDemo.Controllers;

[ApiController]
[Route("api/project")]
public class ProjectController : ControllerBase
{
    private readonly AppDbContext _context;
    
    public ProjectController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(ProjectCreateDto project)
    {
        if (!project.IsValid)
            return BadRequest("Please provide valid project details.");

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized("Invalid user ID");
        
        var newProject = new Project
        {
            Name = project.Name,
            Goal = project.Goal,
            Type = project.Type,
            AIintegration = project.AIintegration,
            SupervisorVisable = project.SupervisorVisable,
            WorkerVisable = project.WorkerVisable,
            UpdatedAt = DateTime.Now,
            UserId = userId
        };
        _context.Projects.Add(newProject);
        await _context.SaveChangesAsync();
        return Ok(newProject);
    }
    
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(int id, ProjectCreateDto project)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid user ID");
        }
        
        var oldProject = await _context.Projects.FindAsync(id);
        
        if (oldProject is null)
        {
            return NotFound();
        }
        
        if (oldProject.UserId != userId)
        {
            return Unauthorized();
        }

        oldProject.Name = project.Name;
        oldProject.Goal = project.Goal;
        oldProject.Type = project.Type;
        oldProject.AIintegration = project.AIintegration;
        oldProject.SupervisorVisable = project.SupervisorVisable;
        oldProject.WorkerVisable = project.WorkerVisable;
        oldProject.UpdatedAt = DateTime.Now;
        oldProject.UserId = userId;
        
        await _context.SaveChangesAsync();
        return Ok(oldProject);
    }
    
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid user ID");
        }
        
        var projects = await _context.Projects.Where(p => p.UserId == userId).ToListAsync();
        return Ok(projects);
    }
    
    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProject(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid user ID");
        }
        
        var project = await _context.Projects.FindAsync(id);
        
        if (project is null)
        {
            return NotFound();
        }
        
        
        if (project.UserId != userId)
        {
            return Unauthorized();
        }
        
        return Ok(project);
    }
    
    
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid user ID");
        }
        
        var project = await _context.Projects.FindAsync(id);
        
        if (project is null)
        {
            return NotFound();
        }
        
        
        if (project.UserId != userId)
        {
            return Unauthorized();
        }

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        return Ok();
    }
}