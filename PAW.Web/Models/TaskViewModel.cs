using TaskItem = PAW.Models.Task;

namespace PAW.Web.Models;

public class TaskViewModel
{
    public IEnumerable<TaskItem> Tasks { get; set; } = [];

    // Estados que maneja la pantalla
    public static readonly string[] Statuses = ["Pendiente", "En progreso", "Completada"];
}