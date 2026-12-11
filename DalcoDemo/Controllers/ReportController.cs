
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
[Route("api/report")]
public class ReportController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(ReportDto report)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid user ID");
        }

        if (!ModelState.IsValid)
        {
            return BadRequest("Please provide valid report details.");
        }

        var task = await _context.Tasks.FindAsync(report.TaskId);

        if (task is null)
        {
            return NotFound("Task not found.");
        }

        var isAssigned = await _context.TaskUsers.AnyAsync(taskUser =>
            taskUser.TaskId == report.TaskId &&
            taskUser.UserId == userId);

        if (!isAssigned)
        {
            return Unauthorized("You are not assigned to this task.");
        }

        var newReport = new Report
        {
            Message = report.Message,
            Difficulties = report.Difficulties,
            TaskId = report.TaskId,
            ProjectId = task.ProjectId,
            UserId = userId
        };

        _context.Reports.Add(newReport);
        await _context.SaveChangesAsync();

        return Ok(newReport);
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid user ID");
        }

        var reports = await _context.Reports
            .Where(report => report.UserId == userId)
            .ToListAsync();

        return Ok(reports);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetReport(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid user ID");
        }

        var report = await _context.Reports.FindAsync(id);

        if (report is null)
        {
            return NotFound();
        }

        if (report.UserId != userId)
        {
            return Unauthorized();
        }

        return Ok(report);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReport(int id)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized("Invalid user ID");
        }

        var report = await _context.Reports.FindAsync(id);

        if (report is null)
        {
            return NotFound();
        }

        if (report.UserId != userId)
        {
            return Unauthorized();
        }

        _context.Reports.Remove(report);
        await _context.SaveChangesAsync();

        return Ok();
    }
}
