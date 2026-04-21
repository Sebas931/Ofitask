using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

/// <summary>
/// Entidad principal del dominio. Representa una tarea dentro del sistema OfiTask.
/// No tiene dependencias externas; cualquier cambio aquí impacta todas las capas.
/// </summary>
public class TaskItem
{
    /// <summary>Identificador único generado por la base de datos.</summary>
    public int Id { get; set; }

    /// <summary>Título descriptivo de la tarea. Máximo 200 caracteres, requerido.</summary>
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Descripción extendida opcional de la tarea.</summary>
    public string? Descripcion { get; set; }

    /// <summary>Estado actual del flujo de trabajo. Se almacena como entero en BD.</summary>
    public TaskItemStatus Estado { get; set; } = TaskItemStatus.Pendiente;

    /// <summary>Nivel de prioridad asignado. Se almacena como entero en BD.</summary>
    public TaskItemPriority Prioridad { get; set; } = TaskItemPriority.Media;

    /// <summary>Fecha UTC en que se creó la tarea. La BD usa GETUTCDATE() como default.</summary>
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    /// <summary>Fecha estimada de entrega. Opcional; null indica sin fecha límite.</summary>
    public DateTime? FechaEstimadaCierre { get; set; }

    /// <summary>Nombre de la persona responsable de completar la tarea. Máximo 100 caracteres.</summary>
    public string Responsable { get; set; } = string.Empty;

    /// <summary>
    /// Indica si la tarea está activa (soft delete).
    /// Las tareas inactivas se excluyen de todas las consultas normales.
    /// </summary>
    public bool Activa { get; set; } = true;
}
