namespace TaskManager.Domain.Enums;

/// <summary>
/// Niveles de prioridad disponibles para una tarea.
/// Los valores enteros se persisten en BD; los nombres de string se serializan en JSON
/// gracias al JsonStringEnumConverter registrado globalmente en Program.cs.
/// </summary>
public enum TaskItemPriority
{
    /// <summary>Prioridad baja: puede esperar sin impactar el flujo principal.</summary>
    Baja = 0,

    /// <summary>Prioridad media: valor por defecto al crear una nueva tarea.</summary>
    Media = 1,

    /// <summary>Prioridad alta: requiere atención inmediata.</summary>
    Alta = 2
}
