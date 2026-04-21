using System.ComponentModel.DataAnnotations;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

/// <summary>
/// Payload mínimo para cambiar únicamente el estado de una tarea.
/// Usado en el body del <c>PATCH /api/tasks/{id}/status</c>.
/// Separado de <see cref="UpdateTaskDto"/> para que el tablero Kanban
/// pueda mover tarjetas sin enviar todos los campos.
/// </summary>
public class UpdateTaskStatusDto
{
    /// <summary>Nuevo estado al que se moverá la tarea. Requerido.</summary>
    [Required(ErrorMessage = "El estado es obligatorio.")]
    public TaskItemStatus Estado { get; set; }
}
