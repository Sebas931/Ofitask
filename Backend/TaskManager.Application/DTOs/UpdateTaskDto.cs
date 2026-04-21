using System.ComponentModel.DataAnnotations;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

/// <summary>
/// Datos requeridos para actualizar completamente una tarea existente.
/// Usado en el body del <c>PUT /api/tasks/{id}</c>.
/// Extiende los campos de creación con el flag <see cref="Activa"/> para soportar soft-delete.
/// </summary>
public class UpdateTaskDto
{
    /// <summary>Nuevo título de la tarea. Requerido, máximo 200 caracteres.</summary>
    [Required(ErrorMessage = "El título es obligatorio.")]
    [MaxLength(200, ErrorMessage = "El título no puede superar los 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Descripción extendida opcional.</summary>
    public string? Descripcion { get; set; }

    /// <summary>Nuevo estado del flujo de trabajo.</summary>
    public TaskItemStatus Estado { get; set; }

    /// <summary>Nuevo nivel de prioridad.</summary>
    public TaskItemPriority Prioridad { get; set; }

    /// <summary>Nueva fecha límite estimada. Null elimina la fecha existente.</summary>
    public DateTime? FechaEstimadaCierre { get; set; }

    /// <summary>Nuevo responsable. Requerido, máximo 100 caracteres.</summary>
    [Required(ErrorMessage = "El responsable es obligatorio.")]
    [MaxLength(100, ErrorMessage = "El responsable no puede superar los 100 caracteres.")]
    public string Responsable { get; set; } = string.Empty;

    /// <summary>
    /// Indica si la tarea debe permanecer activa.
    /// Enviar <c>false</c> realiza un soft-delete (la tarea deja de aparecer en listados).
    /// </summary>
    public bool Activa { get; set; } = true;
}
