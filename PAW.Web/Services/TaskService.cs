using APW.Architecture;
using PAW.Architecture.Providers;
using TaskItem = PAW.Models.Task;

namespace PAW.Web.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetTasksAsync();
    Task<TaskItem?> GetTaskAsync(int id);
    Task<TaskItem?> CreateTaskAsync(TaskItem task);
    Task UpdateTaskAsync(TaskItem task);
    Task UpdateStatusAsync(int id, string status);
    Task DeleteTaskAsync(int id);
}

/// <summary>
/// Consume los endpoints /tasks de PAW.MinimalAPI usando el mismo IRestProvider que ProductService.
/// </summary>
public class TaskService : ServiceBase, ITaskService
{
    // El "/" final es necesario: RestProvider arma la URL como BaseAddress + id,
    // y sin el slash ".../tasks" + "5" terminaría en ".../5".
    private const string _path = "tasks/";
    private readonly IRestProvider _restProvider;

    public TaskService(IRestProvider restProvider, IConfiguration configuration)
    {
        _restProvider = restProvider;
        BaseUrl = configuration["MinimalApiUrl"] ?? "https://localhost:7096/";
    }

    public async Task<IEnumerable<TaskItem>> GetTasksAsync()
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id: null);
        return JsonProvider.DeserializeSimple<List<TaskItem>>(response) ?? [];
    }

    public async Task<TaskItem?> GetTaskAsync(int id)
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id.ToString());
        return JsonProvider.DeserializeSimple<TaskItem>(response);
    }

    public async Task<TaskItem?> CreateTaskAsync(TaskItem task)
    {
        var response = await _restProvider.PostAsync(SetPathUrl(_path), JsonProvider.Serialize(task));
        return JsonProvider.DeserializeSimple<TaskItem>(response);
    }

    public async Task UpdateTaskAsync(TaskItem task)
    {
        await _restProvider.PutAsync(SetPathUrl(_path), task.Id.ToString(), JsonProvider.Serialize(task));
    }

    public async Task UpdateStatusAsync(int id, string status)
    {
        await _restProvider.PatchAsync(SetPathUrl(_path), id.ToString(), JsonProvider.Serialize(new { status }));
    }

    public async Task DeleteTaskAsync(int id)
    {
        await _restProvider.DeleteAsync(SetPathUrl(_path), id.ToString());
    }
}