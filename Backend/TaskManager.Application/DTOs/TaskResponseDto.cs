namespace TaskManager.Application.DTOs;

/// <summary>
/// Representación de una tarea enviada al cliente.
/// Los enums <c>Estado</c> y <c>Prioridad</c> se exponen como strings
/// (ej. "EnProgreso", "Alta") gracias al JsonStringEnumConverter global,
/// en lugar de los valores enteros almacenados en BD.
/// </summary>
public class TaskResponseDto
{
    /// <summary>Identificador único de la tarea.</summary>
    public int Id { get; set; }

    /// <summary>Título descriptivo.</summary>
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Descripción extendida. Puede ser null.</summary>
    public string? Descripcion { get; set; }

    /// <summary>Estado en formato string: "Pendiente" | "EnProgreso" | "Completada".</summary>
    public string Estado { get; set; } = string.Empty;

    /// <summary>Prioridad en formato string: "Baja" | "Media" | "Alta".</summary>
    public string Prioridad { get; set; } = string.Empty;

    /// <summary>Fecha UTC de creación.</summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>Fecha límite estimada. Null si no fue definida.</summary>
    public DateTime? FechaEstimadaCierre { get; set; }

    /// <summary>Nombre del responsable.</summary>
    public string Responsable { get; set; } = string.Empty;

    /// <summary>Indica si la tarea está activa (false = soft-deleted).</summary>
    public bool Activa { get; set; }
}
