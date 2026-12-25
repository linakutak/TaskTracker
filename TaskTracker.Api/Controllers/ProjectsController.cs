using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Infrastructure;

namespace TaskTracker.Api.Controllers;

public record ProjectDto(int Id, string Name);

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly TrackerContext _db;

    public ProjectsController(TrackerContext db) => _db = db;

    [HttpGet]
    public async Task<List<ProjectDto>> GetAll() =>
        await _db.Projects
            .Select(p => new ProjectDto(p.Id, p.Name))
            .ToListAsync();
}