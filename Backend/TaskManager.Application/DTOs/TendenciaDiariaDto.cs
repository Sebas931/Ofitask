namespace TaskManager.Application.DTOs;

/// <summary>
/// Punto de dato para el gráfico de tendencia del Dashboard.
/// Representa la cantidad de tareas creadas en un día específico.
/// </summary>
public class TendenciaDiariaDto
{
    /// <summary>Fecha en formato "yyyy-MM-dd" (ISO 8601, solo fecha).</summary>
    public string Fecha { get; set; } = string.Empty;

    /// <summary>Número de tareas creadas en esa fecha. Es 0 si no hubo actividad.</summary>
    public int Cantidad { get; set; }
}
