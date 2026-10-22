namespace PAW.MinimalAPI.Models;

/// <summary>
/// Cuerpo del PATCH: solo trae lo que se quiere cambiar (en este caso, el estado).
/// </summary>
public class TaskPatchDto
{
    public string? Status { get; set; }
}
