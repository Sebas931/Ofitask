namespace TaskManager.Domain.Enums;

/// <summary>
/// Estados posibles del flujo de trabajo de una tarea.
/// Los valores enteros se persisten en BD; los nombres de string se serializan en JSON
/// gracias al JsonStringEnumConverter registrado globalmente en Program.cs.
/// </summary>
public enum TaskItemStatus
{
    /// <summary>La tarea ha sido creada pero aún no se ha iniciado.</summary>
    Pendiente = 0,

    /// <summary>La tarea está siendo trabajada actualmente.</summary>
    EnProgreso = 1,

    /// <summary>La tarea ha sido finalizada.</summary>
    Completada = 2
}
