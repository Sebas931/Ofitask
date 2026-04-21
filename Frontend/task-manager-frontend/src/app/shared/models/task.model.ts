/** Valores posibles del estado de una tarea. Deben coincidir exactamente con los nombres del enum del backend. */
export type TaskStatus = 'Pendiente' | 'EnProgreso' | 'Completada';

/** Valores posibles de la prioridad de una tarea. Deben coincidir exactamente con los nombres del enum del backend. */
export type TaskPriority = 'Baja' | 'Media' | 'Alta';

/** Representación completa de una tarea recibida desde la API. */
export interface Task {
  id: number;
  titulo: string;
  descripcion?: string;
  /** Estado actual en el flujo de trabajo. */
  estado: TaskStatus;
  prioridad: TaskPriority;
  /** Fecha UTC de creación en formato ISO 8601. */
  fechaCreacion: string;
  /** Fecha límite estimada en formato ISO 8601. Ausente si no fue definida. */
  fechaEstimadaCierre?: string;
  responsable: string;
  /** false indica soft-delete; estas tareas no aparecen en listados normales. */
  activa: boolean;
}

/** Payload para crear una nueva tarea (POST /api/tasks). */
export interface CreateTaskDto {
  titulo: string;
  descripcion?: string;
  estado: TaskStatus;
  prioridad: TaskPriority;
  fechaEstimadaCierre?: string;
  responsable: string;
}

/** Payload para actualizar completamente una tarea (PUT /api/tasks/:id). */
export interface UpdateTaskDto extends CreateTaskDto {
  /** Permite reactivar una tarea mediante soft-delete inverso. */
  activa: boolean;
}

/** Payload mínimo para mover una tarea en el tablero Kanban (PATCH /api/tasks/:id/status). */
export interface UpdateTaskStatusDto {
  estado: TaskStatus;
}
