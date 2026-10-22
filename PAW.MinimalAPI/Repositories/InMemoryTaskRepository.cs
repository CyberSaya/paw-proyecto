using TaskItem = PAW.Models.Task;

namespace PAW.MinimalAPI.Repositories;

/// <summary>
/// Implementación en memoria de <see cref="ITaskRepository"/>.
/// Se registra como Singleton: una sola instancia vive mientras la API esté corriendo,
/// así que los cambios se mantienen entre requests y se pierden al reiniciar.
/// No usa Entity Framework ni DbContext.
/// </summary>
public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks;
    private readonly object _lock = new();
    private int _nextId;

    public InMemoryTaskRepository()
    {
        var now = DateTime.Now;
        _tasks =
        [
            new TaskItem { Id = 1, Name = "Configurar repositorio", Description = "Crear el tag tarea-2 y preparar paw-proyecto", Status = "Completada", DueDate = now.Date.AddDays(-3), CreatedAt = now, LastModified = now, ModifiedBy = "Seed" },
            new TaskItem { Id = 2, Name = "Crear PAW.MinimalAPI", Description = "Proyecto Web API .NET 8 sin controladores", Status = "En progreso", DueDate = now.Date.AddDays(1), CreatedAt = now, LastModified = now, ModifiedBy = "Seed" },
            new TaskItem { Id = 3, Name = "Pantalla de Tasks", Description = "Vista en PAW.Web con el CRUD completo", Status = "Pendiente", DueDate = now.Date.AddDays(2), CreatedAt = now, LastModified = now, ModifiedBy = "Seed" },
            new TaskItem { Id = 4, Name = "Probar endpoints", Description = "GET, POST, PUT, PATCH y DELETE desde Swagger", Status = "Pendiente", DueDate = now.Date.AddDays(3), CreatedAt = now, LastModified = now, ModifiedBy = "Seed" },
            new TaskItem { Id = 5, Name = "Subir la tarea", Description = "Commits descriptivos y tag tarea-3", Status = "Pendiente", DueDate = now.Date.AddDays(5), CreatedAt = now, LastModified = now, ModifiedBy = "Seed" }
        ];
        _nextId = _tasks.Max(t => t.Id) + 1;
    }

    public IEnumerable<TaskItem> GetAll()
    {
        lock (_lock)
        {
            return _tasks.OrderBy(t => t.Id).ToList();
        }
    }

    public TaskItem? GetById(int id)
    {
        lock (_lock)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
    }

    public TaskItem Add(TaskItem task)
    {
        lock (_lock)
        {
            var now = DateTime.Now;
            task.Id = _nextId++;
            task.Status = string.IsNullOrWhiteSpace(task.Status) ? "Pendiente" : task.Status;
            task.CreatedAt = now;
            task.LastModified = now;
            _tasks.Add(task);
            return task;
        }
    }

    public bool Update(int id, TaskItem task)
    {
        lock (_lock)
        {
            var existing = _tasks.FirstOrDefault(t => t.Id == id);
            if (existing is null)
                return false;

            existing.Name = task.Name;
            existing.Description = task.Description;
            existing.Status = task.Status;
            existing.DueDate = task.DueDate;
            existing.ModifiedBy = task.ModifiedBy;
            existing.LastModified = DateTime.Now;
            return true;
        }
    }

    public bool UpdateStatus(int id, string status)
    {
        lock (_lock)
        {
            var existing = _tasks.FirstOrDefault(t => t.Id == id);
            if (existing is null)
                return false;

            existing.Status = status;
            existing.LastModified = DateTime.Now;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var existing = _tasks.FirstOrDefault(t => t.Id == id);
            if (existing is null)
                return false;

            _tasks.Remove(existing);
            return true;
        }
    }
}
