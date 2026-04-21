using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Enums;

namespace TaskManager.API.Controllers;

/// <summary>
/// Controlador REST para la gestión de tareas.
/// Todas las rutas se encuentran bajo el prefijo <c>/api/tasks</c>.
/// Los enums se reciben y devuelven como strings gracias al JsonStringEnumConverter global.
/// </summary>
[ApiController]
[Route("api/tasks")]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;

    public TasksController(ITaskService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista todas las tareas activas. Admite filtro opcional por estado.
    /// </summary>
    /// <param name="estado">Estado por el que filtrar (Pendiente, EnProgreso, Completada). Opcional.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] TaskItemStatus? estado = null)
    {
        var tasks = await _service.GetAllAsync(estado);
        return Ok(tasks);
    }

    /// <summary>
    /// Retorna el resumen estadístico: totales, distribución por estado/prioridad
    /// y tendencia de creación diaria de los últimos 30 días.
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(SummaryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary()
    {
        var summary = await _service.GetSummaryAsync();
        return Ok(summary);
    }

    /// <summary>Obtiene una tarea por su Id.</summary>
    /// <param name="id">Identificador de la tarea.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _service.GetByIdAsync(id);
        return task is null
            ? NotFound(new { message = $"Tarea con Id {id} no encontrada." })
            : Ok(task);
    }

    /// <summary>Crea una nueva tarea con los datos del body.</summary>
    /// <param name="dto">Datos de la nueva tarea.</param>
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Actualiza todos los campos de una tarea existente (reemplazo completo).
    /// Para cambiar solo el estado, usar PATCH /status.
    /// </summary>
    /// <param name="id">Identificador de la tarea a actualizar.</param>
    /// <param name="dto">Nuevos valores para todos los campos.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null
            ? NotFound(new { message = $"Tarea con Id {id} no encontrada." })
            : Ok(updated);
    }

    /// <summary>
    /// Cambia únicamente el estado de una tarea. Endpoint ligero usado por el tablero Kanban
    /// al arrastrar una tarjeta entre columnas, sin necesidad de enviar todos los campos.
    /// </summary>
    /// <param name="id">Identificador de la tarea.</param>
    /// <param name="dto">Objeto con el nuevo estado.</param>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto dto)
    {
        var success = await _service.UpdateStatusAsync(id, dto);
        return success
            ? NoContent()
            : NotFound(new { message = $"Tarea con Id {id} no encontrada." });
    }
}
