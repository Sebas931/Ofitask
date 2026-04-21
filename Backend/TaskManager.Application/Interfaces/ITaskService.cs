using TaskManager.Application.DTOs;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Interfaces;

/// <summary>
/// Contrato de la capa de negocio para la gestión de tareas.
/// Trabaja exclusivamente con DTOs; nunca expone entidades de dominio hacia la capa API.
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Obtiene todas las tareas activas transformadas a DTO, con filtro opcional por estado.
    /// </summary>
    Task<IEnumerable<TaskResponseDto>> GetAllAsync(TaskItemStatus? estado = null);

    /// <summary>
    /// Obtiene una tarea por Id. Devuelve <c>null</c> si no existe.
    /// </summary>
    Task<TaskResponseDto?> GetByIdAsync(int id);

    /// <summary>Crea una nueva tarea a partir del DTO de entrada y devuelve el DTO resultante.</summary>
    Task<TaskResponseDto> CreateAsync(CreateTaskDto dto);

    /// <summary>
    /// Actualiza todos los campos de una tarea existente.
    /// Devuelve <c>null</c> si el Id no corresponde a ninguna tarea.
    /// </summary>
    Task<TaskResponseDto?> UpdateAsync(int id, UpdateTaskDto dto);

    /// <summary>
    /// Cambia únicamente el estado de una tarea (operación ligera del tablero Kanban).
    /// Devuelve <c>false</c> si el Id no existe.
    /// </summary>
    Task<bool> UpdateStatusAsync(int id, UpdateTaskStatusDto dto);

    /// <summary>Devuelve el resumen estadístico para el Dashboard.</summary>
    Task<SummaryDto> GetSummaryAsync();
}
