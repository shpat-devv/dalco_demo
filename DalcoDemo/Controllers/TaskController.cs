using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using DalcoDemo.Models;
using DalcoDemo.Dtos;
using DalcoDemo.Data;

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
            return BadRequest("Please provide valid task details");

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized("Invalid user ID");

        var referenceError = await ValidateReferences(task, userId);
        if (referenceError is not null)
            return referenceError;

        var newTask = new ProjectTask
        {
            Name = task.Name,
            Goal = task.Goal,
            UpdateFrequency = task.UpdateFrequency,
            UpdatedAt = DateTime.UtcNow,
            Progress = task.Progress,
            Completed = task.Completed,
            ProjectId = task.ProjectId,
            SupervisorId = task.SupervisorId,
        };

        await using var transaction = await _context.Database.BeginTransactionAsync();
        _context.Tasks.Add(newTask);
        await _context.SaveChangesAsync();

        _context.TaskUsers.AddRange(task.WorkerIds.Select(id => new TaskUser
        {
            TaskId = newTask.Id,
            UserId = id
        }));
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Ok(newTask);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized("Invalid user ID");

        var task = await _context.Tasks.FindAsync(id);
        if (task is null)
            return NotFound("Task not found");

        if (!await IsOwnedBy(userId, task.ProjectId))
            return Unauthorized();

        var taskUsers = await _context.TaskUsers.Where(tu => tu.TaskId == id).ToListAsync();
        _context.TaskUsers.RemoveRange(taskUsers);
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return Ok("Task deleted successfully");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TaskCreateDto task)
    {
        if (!task.IsValid)
            return BadRequest("Please provide valid task details");

        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized("Invalid user ID");

        var existingTask = await _context.Tasks.FindAsync(id);
        if (existingTask is null)
            return NotFound("Task not found");

        if (!await IsOwnedBy(userId, existingTask.ProjectId))
            return Unauthorized();

        var referenceError = await ValidateReferences(task, userId);
        if (referenceError is not null)
            return referenceError;

        var existingTaskUsers = await _context.TaskUsers.Where(tu => tu.TaskId == id).ToListAsync();
        var requestedWorkerIds = task.WorkerIds.ToHashSet();
        var retainedWorkerIds = new HashSet<int>();

        await using var transaction = await _context.Database.BeginTransactionAsync();

        foreach (var taskUser in existingTaskUsers)
        {
            if (!requestedWorkerIds.Contains(taskUser.UserId) || !retainedWorkerIds.Add(taskUser.UserId))
                _context.TaskUsers.Remove(taskUser);
        }

        existingTask.Name = task.Name;
        existingTask.Goal = task.Goal;
        existingTask.UpdateFrequency = task.UpdateFrequency;
        existingTask.UpdatedAt = DateTime.UtcNow;
        existingTask.Progress = task.Progress;
        existingTask.Completed = task.Completed;
        existingTask.ProjectId = task.ProjectId;
        existingTask.SupervisorId = task.SupervisorId;

        _context.TaskUsers.AddRange(requestedWorkerIds.Except(retainedWorkerIds).Select(workerId => new TaskUser
        {
            TaskId = id,
            UserId = workerId
        }));

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Ok(existingTask);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized("Invalid user ID");

        var tasks = await _context.Tasks
            .Where(task => _context.Projects.Any(project =>
                project.Id == task.ProjectId && project.UserId == userId))
            .OrderBy(task => task.Id)
            .ToListAsync();
        var taskIds = tasks.Select(task => task.Id).ToArray();
        var taskUsers = await _context.TaskUsers
            .Where(taskUser => taskIds.Contains(taskUser.TaskId))
            .ToListAsync();
        var usersByTask = taskUsers.ToLookup(taskUser => taskUser.TaskId, taskUser => taskUser.UserId);

        return Ok(tasks.Select(task => new
        {
            Task = task,
            UserIds = usersByTask[task.Id]
        }));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized("Invalid user ID");

        var task = await _context.Tasks.FirstOrDefaultAsync(task => task.Id == id);
        if (task is null)
            return NotFound("Task not found");

        if (!await IsOwnedBy(userId, task.ProjectId))
            return Unauthorized();

        var taskUsers = await _context.TaskUsers
            .Where(taskUser => taskUser.TaskId == id)
            .Select(taskUser => taskUser.UserId)
            .ToListAsync();

        return Ok(new
        {
            Task = task,
            UserIds = taskUsers
        });
    }

    private async Task<IActionResult?> ValidateReferences(TaskCreateDto task, int userId)
    {
        var project = await _context.Projects.AsNoTracking()
            .FirstOrDefaultAsync(project => project.Id == task.ProjectId);
        if (project is null)
            return BadRequest("Project not found");

        if (project.UserId != userId)
            return Unauthorized();

        var referencedUserIds = task.WorkerIds.Append(task.SupervisorId).Distinct().ToArray();
        var existingUserCount = await _context.Users
            .CountAsync(user => referencedUserIds.Contains(user.Id));
        if (existingUserCount != referencedUserIds.Length)
            return BadRequest("Supervisor or worker user not found");

        return null;
    }

    private Task<bool> IsOwnedBy(int userId, int projectId) =>
        _context.Projects.AnyAsync(project => project.Id == projectId && project.UserId == userId);
}