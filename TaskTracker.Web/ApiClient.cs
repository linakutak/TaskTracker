namespace TaskTracker.Web
{
    using System.Net.Http.Headers;
    using global::TaskTracker.Domain;
    using TaskTracker.Domain;

    public record ProjectItem(int Id, string Name);
    public record TaskRow(int Id, string Title, TaskState Status, int ProjectId);
    public record TokenResult(string Token);

    public class ApiClient(HttpClient http)
    {
        public async Task<bool> Login(string username, string password)
        {
            var res = await http.PostAsJsonAsync("api/auth/login", new { username, password });
            if (!res.IsSuccessStatusCode) return false;
            var data = await res.Content.ReadFromJsonAsync<TokenResult>();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", data!.Token);
            return true;
        }

        public Task<List<ProjectItem>?> Projects() => http.GetFromJsonAsync<List<ProjectItem>>("api/projects");
        public Task<List<TaskRow>?> Tasks(int id) => http.GetFromJsonAsync<List<TaskRow>>($"api/tasks?projectId={id}");

        public async Task Add(string title, int projectId) =>
            (await http.PostAsJsonAsync("api/tasks", new { title, projectId })).EnsureSuccessStatusCode();

        public async Task SetStatus(int id, TaskState status) =>
            (await http.PutAsJsonAsync($"api/tasks/{id}/status", new { status })).EnsureSuccessStatusCode();
    }
}
