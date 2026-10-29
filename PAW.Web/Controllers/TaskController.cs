using Microsoft.AspNetCore.Mvc;
using PAW.Web.Models;
using PAW.Web.Services;
using TaskItem = PAW.Models.Task;

namespace PAW.Web.Controllers;

public class TaskController : ControllerBase
{
    private const string ApiDownMessage =
        "No se pudo conectar con PAW.MinimalAPI. Verifica que el proyecto esté corriendo.";

    private readonly ITaskService _taskService;
    private readonly ILogger<TaskController> _logger;

    public TaskController(ITaskService taskService, ILogger<TaskController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    // GET /Task
    public async Task<IActionResult> Index()
    {
        var viewModel = new TaskViewModel();
        try
        {
            viewModel.Tasks = await _taskService.GetTasksAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cargar las tareas");
            TempData["Error"] = ApiDownMessage;
        }
        return View(viewModel);
    }

    // GET /Task/Create
    public IActionResult Create()
    {
        return View(new TaskItem { Status = "Pendiente", DueDate = DateTime.Today.AddDays(7) });
    }

    // POST /Task/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Name))
            ModelState.AddModelError(nameof(TaskItem.Name), "El nombre es obligatorio.");

        if (!ModelState.IsValid)
            return View(task);

        try
        {
            task.ModifiedBy = "PAW.Web";
            await _taskService.CreateTaskAsync(task);
            TempData["Success"] = "Tarea creada.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear la tarea");
            TempData["Error"] = ApiDownMessage;
            return View(task);
        }
    }

    // GET /Task/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var task = await FindAsync(id);
        return task is null ? RedirectToAction(nameof(Index)) : View(task);
    }

    // POST /Task/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TaskItem task)
    {
        task.Id = id;
        if (string.IsNullOrWhiteSpace(task.Name))
            ModelState.AddModelError(nameof(TaskItem.Name), "El nombre es obligatorio.");

        if (!ModelState.IsValid)
            return View(task);

        try
        {
            task.ModifiedBy = "PAW.Web";
            await _taskService.UpdateTaskAsync(task);
            TempData["Success"] = "Tarea actualizada.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar la tarea {Id}", id);
            TempData["Error"] = ApiDownMessage;
            return View(task);
        }
    }

    // POST /Task/Complete/5  (usa PATCH en la API)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        try
        {
            await _taskService.UpdateStatusAsync(id, "Completada");
            TempData["Success"] = "Tarea marcada como completada.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al completar la tarea {Id}", id);
            TempData["Error"] = ApiDownMessage;
        }
        return RedirectToAction(nameof(Index));
    }

    // GET /Task/Delete/5  (pantalla de confirmación)
    public async Task<IActionResult> Delete(int id)
    {
        var task = await FindAsync(id);
        return task is null ? RedirectToAction(nameof(Index)) : View(task);
    }

    // POST /Task/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _taskService.DeleteTaskAsync(id);
            TempData["Success"] = "Tarea eliminada.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar la tarea {Id}", id);
            TempData["Error"] = ApiDownMessage;
        }
        return RedirectToAction(nameof(Index));
    }

    // Busca una tarea; si no existe o la API no responde, deja el mensaje en TempData.
    private async Task<TaskItem?> FindAsync(int id)
    {
        try
        {
            var task = await _taskService.GetTaskAsync(id);
            if (task is null)
                TempData["Error"] = $"No existe la tarea {id}.";
            return task;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar la tarea {Id}", id);
            TempData["Error"] = $"No se encontró la tarea {id} o la API no responde.";
            return null;
        }
    }
}