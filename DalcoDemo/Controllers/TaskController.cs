using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using DalcoDemo.Models;
using DalcoDemo.Dtos;
using DalcoDemo.Data;
using Microsoft.AspNetCore.Identity;

namespace DalcoDemo.Controllers;

[ApiController]
[Authorize]
[Route("api/task")]
public class TaskController : ControllerBase
{
    private readonly AppDbContext _context;

    public TaskController(AppDbContext context)
    {
        _context = context;
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(TaskCreateDto task)
    {
        if (!task.IsValid)
        {
            return BadRequest("Please provide valid task details");
        }
        
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized("Invalid user ID");
        
        if (User.FindFirstValue(ClaimTypes.Role) != "Admin")
            return Unauthorized("Unauthorized");
        
        var newTask = new ProjectTask
        {
            Name = task.Name,
            Goal = task.Goal,
            UpdateFrequency = task.UpdateFrequency,
            UpdatedAt = DateTime.UtcNow,
            Progress = task.Progress,
            Completed = task.Completed,
            ProjectId = task.ProjectId,
            UserId = userId
        };
        
        await _context.Tasks.AddAsync(newTask);
        await _context.SaveChangesAsync();
        
        foreach (var id in task.UserIds)
        {
            //TODO validate user existence
            var taskUser = new TaskUser
            {
                TaskId = newTask.Id,
                UserId = id
            };

            await _context.TaskUsers.AddAsync(taskUser);
        }
        
        await _context.SaveChangesAsync();

        return Ok(newTask);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized("Invalid user ID");

        if (User.FindFirstValue(ClaimTypes.Role) != "Admin")
            return Unauthorized("Unauthorized");

        var task = await _context.Tasks.FindAsync(id);

        if (task == null)
            return NotFound("Task not found");

        var taskUsers = _context.TaskUsers.Where(tu => tu.TaskId == id);

        _context.TaskUsers.RemoveRange(taskUsers);
        _context.Tasks.Remove(task);

        await _context.SaveChangesAsync();

        return Ok("Task deleted successfully");
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TaskCreateDto task)
    {
        if (!task.IsValid)
        {
            return BadRequest("Please provide valid task details");
        }

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized("Invalid user ID");

        if (User.FindFirstValue(ClaimTypes.Role) != "Admin")
            return Unauthorized("Unauthorized");

        var existingTask = await _context.Tasks.FindAsync(id);

        if (existingTask == null)
            return NotFound("Task not found");

        existingTask.Name = task.Name;
        existingTask.Goal = task.Goal;
        existingTask.UpdateFrequency = task.UpdateFrequency;
        existingTask.UpdatedAt = DateTime.UtcNow;
        existingTask.Progress = task.Progress;
        existingTask.Completed = task.Completed;
        existingTask.ProjectId = task.ProjectId;

        var existingTaskUsers = _context.TaskUsers
            .Where(tu => tu.TaskId == id);

        _context.TaskUsers.RemoveRange(existingTaskUsers);

        foreach (var assignedUserId in task.UserIds)
        {
            //TODO validate user existence
            var taskUser = new TaskUser
            {
                TaskId = id,
                UserId = assignedUserId
            };

            await _context.TaskUsers.AddAsync(taskUser);
        }

        await _context.SaveChangesAsync();

        return Ok(existingTask);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized("Invalid user ID");

        if (User.FindFirstValue(ClaimTypes.Role) != "Admin")
            return Unauthorized("Unauthorized");

        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
            return NotFound("Task not found");

        var taskUsers = await _context.TaskUsers
            .Where(tu => tu.TaskId == id)
            .Select(tu => tu.UserId)
            .ToListAsync();

        return Ok(new
        {
            Task = task,
            UserIds = taskUsers
        });
    }
}