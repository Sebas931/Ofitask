namespace TaskManager.Application.DTOs;

/// <summary>
/// Resumen estadístico de tareas activas para el Dashboard.
/// Devuelto por <c>GET /api/tasks/summary</c>.
/// </summary>
public class SummaryDto
{
    /// <summary>Total de tareas activas en el sistema.</summary>
    public int TotalTareas { get; set; }

    /// <summary>
    /// Cantidad de tareas agrupadas por estado.
    /// Claves posibles: "Pendiente", "EnProgreso", "Completada".
    /// </summary>
    public Dictionary<string, int> PorEstado { get; set; } = new();

    /// <summary>
    /// Cantidad de tareas agrupadas por prioridad.
    /// Claves posibles: "Baja", "Media", "Alta".
    /// </summary>
    public Dictionary<string, int> PorPrioridad { get; set; } = new();

    /// <summary>
    /// Tendencia de creación de tareas para los últimos 30 días.
    /// Siempre contiene exactamente 30 entradas (días sin actividad tienen Cantidad = 0).
    /// </summary>
    public List<TendenciaDiariaDto> TendenciaDiaria { get; set; } = new();
}
