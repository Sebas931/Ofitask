using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Services;

/// <summary>
/// Implementación de la lógica de negocio para la gestión de tareas.
/// Actúa como intermediario entre la capa API y el repositorio:
/// valida entradas, orquesta operaciones y convierte entidades a DTOs.
/// </summary>
public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TaskResponseDto>> GetAllAsync(TaskItemStatus? estado = null)
    {
        var tasks = await _repository.GetAllAsync(estado);
        return tasks.Select(MapToDto);
    }

    /// <inheritdoc/>
    public async Task<TaskResponseDto?> GetByIdAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id);
        return task is null ? null : MapToDto(task);
    }

    /// <inheritdoc/>
    public async Task<TaskResponseDto> CreateAsync(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Titulo               = dto.Titulo,
            Descripcion          = dto.Descripcion,
            Estado               = dto.Estado,
            Prioridad            = dto.Prioridad,
            FechaCreacion        = DateTime.UtcNow,
            FechaEstimadaCierre  = dto.FechaEstimadaCierre,
            Responsable          = dto.Responsable,
            Activa               = true
        };

        var created = await _repository.CreateAsync(task);
        return MapToDto(created);
    }

    /// <inheritdoc/>
    public async Task<TaskResponseDto?> UpdateAsync(int id, UpdateTaskDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return null;

        existing.Titulo              = dto.Titulo;
        existing.Descripcion         = dto.Descripcion;
        existing.Estado              = dto.Estado;
        existing.Prioridad           = dto.Prioridad;
        existing.FechaEstimadaCierre = dto.FechaEstimadaCierre;
        existing.Responsable         = dto.Responsable;
        existing.Activa              = dto.Activa;

        var updated = await _repository.UpdateAsync(existing);
        return MapToDto(updated);
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateStatusAsync(int id, UpdateTaskStatusDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;

        existing.Estado = dto.Estado;
        await _repository.UpdateAsync(existing);
        return true;
    }

    /// <inheritdoc/>
    public async Task<SummaryDto> GetSummaryAsync()
    {
        return await _repository.GetSummaryAsync();
    }

    /// <summary>
    /// Convierte una entidad <see cref="TaskItem"/> al DTO de respuesta.
    /// Los enums se exponen como string vía <c>ToString()</c>; el serializador global
    /// se encarga de mantener ese formato en la respuesta JSON.
    /// </summary>
    private static TaskResponseDto MapToDto(TaskItem task) => new()
    {
        Id                   = task.Id,
        Titulo               = task.Titulo,
        Descripcion          = task.Descripcion,
        Estado               = task.Estado.ToString(),
        Prioridad            = task.Prioridad.ToString(),
        FechaCreacion        = task.FechaCreacion,
        FechaEstimadaCierre  = task.FechaEstimadaCierre,
        Responsable          = task.Responsable,
        Activa               = task.Activa
    };
}
