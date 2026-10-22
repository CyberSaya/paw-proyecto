using TaskItem = PAW.Models.Task;

namespace PAW.MinimalAPI.Repositories;

/// <summary>
/// Contrato para acceder a las tareas. Los endpoints dependen de esta interfaz,
/// no de una implementación concreta (Inversión de Control).
/// </summary>
public interface ITaskRepository
{
    IEnumerable<TaskItem> GetAll();
    TaskItem? GetById(int id);
    TaskItem Add(TaskItem task);
    bool Update(int id, TaskItem task);
    bool UpdateStatus(int id, string status);
    bool Delete(int id);
}