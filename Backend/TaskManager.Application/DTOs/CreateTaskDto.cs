using System.ComponentModel.DataAnnotations;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

/// <summary>
/// Datos requeridos para crear una nueva tarea.
/// Usado en el body del <c>POST /api/tasks</c>.
/// </summary>
public class CreateTaskDto
{
    /// <summary>Título de la tarea. Requerido, máximo 200 caracteres.</summary>
    [Required(ErrorMessage = "El título es obligatorio.")]
    [MaxLength(200, ErrorMessage = "El título no puede superar los 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Descripción extendida opcional.</summary>
    public string? Descripcion { get; set; }

    /// <summary>Estado inicial. Por defecto <see cref="TaskItemStatus.Pendiente"/>.</summary>
    public TaskItemStatus Estado { get; set; } = TaskItemStatus.Pendiente;

    /// <summary>Prioridad de la tarea. Por defecto <see cref="TaskItemPriority.Media"/>.</summary>
    public TaskItemPriority Prioridad { get; set; } = TaskItemPriority.Media;

    /// <summary>Fecha límite estimada de entrega. Opcional.</summary>
    public DateTime? FechaEstimadaCierre { get; set; }

    /// <summary>Nombre del responsable. Requerido, máximo 100 caracteres.</summary>
    [Required(ErrorMessage = "El responsable es obligatorio.")]
    [MaxLength(100, ErrorMessage = "El responsable no puede superar los 100 caracteres.")]
    public string Responsable { get; set; } = string.Empty;
}
