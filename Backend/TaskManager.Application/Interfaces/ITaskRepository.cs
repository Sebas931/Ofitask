using TaskManager.Application.DTOs;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Interfaces;

/// <summary>
/// Contrato de acceso a datos para la entidad <see cref="TaskItem"/>.
/// La capa Application depende de esta abstracción, no de la implementación concreta,
/// lo que permite sustituir el proveedor de BD sin cambiar la lógica de negocio.
/// </summary>
public interface ITaskRepository
{
    /// <summary>
    /// Devuelve todas las tareas activas, con filtro opcional por estado.
    /// </summary>
    /// <param name="estado">Si se provee, filtra las tareas por ese estado.</param>
    Task<IEnumerable<TaskItem>> GetAllAsync(TaskItemStatus? estado = null);

    /// <summary>
    /// Busca una tarea por su identificador. Incluye tareas inactivas.
    /// </summary>
    /// <param name="id">Identificador de la tarea.</param>
    /// <returns>La entidad encontrada o <c>null</c> si no existe.</returns>
    Task<TaskItem?> GetByIdAsync(int id);

    /// <summary>Persiste una nueva tarea y devuelve la entidad con el Id generado.</summary>
    Task<TaskItem> CreateAsync(TaskItem task);

    /// <summary>Actualiza todos los campos de una tarea existente y devuelve la entidad actualizada.</summary>
    Task<TaskItem> UpdateAsync(TaskItem task);

    /// <summary>
    /// Calcula el resumen estadístico de tareas activas:
    /// totales, distribución por estado, por prioridad y tendencia de creación diaria (últimos 30 días).
    /// </summary>
    Task<SummaryDto> GetSummaryAsync();
}
