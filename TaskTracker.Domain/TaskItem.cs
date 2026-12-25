
namespace TaskTracker.Domain
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public TaskState Status { get; set; } = TaskState.Todo;

        public int ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}
