using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Domain;
using TaskTracker.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace TaskTracker.Api.Controllers;


public record TaskDto(int Id, string Title, TaskState Status, int ProjectId);
public record CreateTaskDto([Required, MaxLength(200)] string Title, int ProjectId);

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TrackerContext _db;
    private readonly INotificationPublisher _notify;
    private readonly ILogger<TasksController> _logger;

    public TasksController(TrackerContext db, INotificationPublisher notify,
    ILogger<TasksController> logger)
    {
        _db = db;
        _notify = notify;
        _logger = logger;
    }

    [HttpGet]
    public async Task<List<TaskDto>> GetByProject(int projectId) =>
        await _db.TaskItems
            .Where(t => t.ProjectId == projectId)
            .Select(t => new TaskDto(t.Id, t.Title, t.Status, t.ProjectId))
            .ToListAsync();

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create(CreateTaskDto input)
    {
        if (!await _db.Projects.AnyAsync(p => p.Id == input.ProjectId))
            return NotFound("Project not found");

        var task = new TaskItem { Title = input.Title, ProjectId = input.ProjectId };
        _db.TaskItems.Add(task);
        await _db.SaveChangesAsync();

        var result = new TaskDto(task.Id, task.Title, task.Status, task.ProjectId);
        return CreatedAtAction(nameof(GetByProject), new { projectId = task.ProjectId }, result);
    }
    public record UpdateStatusDto(TaskState Status);

    [Authorize]
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateStatusDto input)
    {
        if (!Enum.IsDefined(input.Status)) return BadRequest("Invalid status");

        var task = await _db.TaskItems.FindAsync(id);
        if (task is null) return NotFound();

        task.Status = input.Status;
        await _db.SaveChangesAsync();
        try
        {
            await _notify.PublishAsync($"Task {task.Id} is now {task.Status}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Notification failed for task {Id}", task.Id);
        }
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.TaskItems.FindAsync(id);
        if (task is null) return NotFound();

        _db.TaskItems.Remove(task);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}