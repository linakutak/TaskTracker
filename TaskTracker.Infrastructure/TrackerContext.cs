namespace TaskTracker.Infrastructure;

using Microsoft.EntityFrameworkCore;
using TaskTracker.Domain;


public class TrackerContext : DbContext
{
    public TrackerContext(DbContextOptions<TrackerContext> options) : base(options) { }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Project>().HasData(
            new Project { Id = 1, Name = "Website" },
            new Project { Id = 2, Name = "Mobile App" });

        b.Entity<TaskItem>().HasData(
            new TaskItem { Id = 1, Title = "Design homepage", ProjectId = 1 },
            new TaskItem { Id = 2, Title = "Implement login", ProjectId = 1 },
            new TaskItem { Id = 3, Title = "Set up project", ProjectId = 2 });
    }
}
