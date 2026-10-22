using PAW.MinimalAPI.Models;
using PAW.MinimalAPI.Repositories;
using TaskItem = PAW.Models.Task;

var builder = WebApplication.CreateBuilder(args);

// Swagger para probar los endpoints
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Dependency Injection / IoC: cuando un endpoint pida ITaskRepository,
// el contenedor entrega siempre la misma instancia de InMemoryTaskRepository.
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Todas las rutas de tareas comparten el prefijo /tasks
var tasks = app.MapGroup("/tasks").WithTags("Tasks");

tasks.MapGet("/", GetAllTasks);
tasks.MapGet("/{id:int}", GetTask);
tasks.MapPost("/", CreateTask);
tasks.MapPut("/{id:int}", UpdateTask);
tasks.MapPatch("/{id:int}", PatchTask);
tasks.MapDelete("/{id:int}", DeleteTask);

app.Run();

// ---- Handlers ----
// El parámetro ITaskRepository lo resuelve el contenedor de DI automáticamente.

static IResult GetAllTasks(ITaskRepository repository)
{
    return TypedResults.Ok(repository.GetAll());
}

static IResult GetTask(int id, ITaskRepository repository)
{
    var task = repository.GetById(id);
    return task is null ? TypedResults.NotFound() : TypedResults.Ok(task);
}

static IResult CreateTask(TaskItem task, ITaskRepository repository)
{
    if (string.IsNullOrWhiteSpace(task.Name))
        return TypedResults.BadRequest("El nombre de la tarea es obligatorio.");

    var created = repository.Add(task);
    return TypedResults.Created($"/tasks/{created.Id}", created);
}

static IResult UpdateTask(int id, TaskItem task, ITaskRepository repository)
{
    if (string.IsNullOrWhiteSpace(task.Name))
        return TypedResults.BadRequest("El nombre de la tarea es obligatorio.");

    return repository.Update(id, task) ? TypedResults.NoContent() : TypedResults.NotFound();
}

static IResult PatchTask(int id, TaskPatchDto patch, ITaskRepository repository)
{
    if (string.IsNullOrWhiteSpace(patch.Status))
        return TypedResults.BadRequest("Debe indicar el nuevo estado.");

    return repository.UpdateStatus(id, patch.Status) ? TypedResults.NoContent() : TypedResults.NotFound();
}

static IResult DeleteTask(int id, ITaskRepository repository)
{
    return repository.Delete(id) ? TypedResults.NoContent() : TypedResults.NotFound();
}
