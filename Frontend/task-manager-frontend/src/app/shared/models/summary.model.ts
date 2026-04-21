/** Un punto de dato para el gráfico de tendencia: cantidad de tareas creadas en una fecha específica. */
export interface TendenciaDiaria {
  /** Fecha en formato "yyyy-MM-dd". */
  fecha: string;
  /** Número de tareas creadas ese día (0 si no hubo actividad). */
  cantidad: number;
}

/** Resumen estadístico devuelto por GET /api/tasks/summary. Usado por el Dashboard. */
export interface SummaryDto {
  /** Total de tareas activas en el sistema. */
  totalTareas: number;
  /** Conteo de tareas agrupadas por estado. Claves: "Pendiente", "EnProgreso", "Completada". */
  porEstado: Record<string, number>;
  /** Conteo de tareas agrupadas por prioridad. Claves: "Baja", "Media", "Alta". */
  porPrioridad: Record<string, number>;
  /** Serie temporal de los últimos 30 días para el gráfico de línea. Siempre 30 entradas. */
  tendenciaDiaria: TendenciaDiaria[];
}
