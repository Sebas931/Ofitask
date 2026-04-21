import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Task, CreateTaskDto, UpdateTaskDto, UpdateTaskStatusDto, TaskStatus } from '../../shared/models/task.model';
import { SummaryDto } from '../../shared/models/summary.model';

/**
 * Servicio centralizado para todas las operaciones contra la API de tareas.
 * Es el único lugar donde se construyen las URLs; los componentes nunca acceden
 * directamente a HttpClient ni conocen la URL base.
 */
@Injectable({ providedIn: 'root' })
export class TaskService {
  private readonly url = `${environment.apiUrl}/tasks`;

  constructor(private http: HttpClient) {}

  /**
   * Obtiene todas las tareas activas.
   * @param estado Si se provee, filtra las tareas por ese estado (query param).
   */
  getAll(estado?: TaskStatus): Observable<Task[]> {
    let params = new HttpParams();
    if (estado) params = params.set('estado', estado);
    return this.http.get<Task[]>(this.url, { params });
  }

  /** Obtiene una tarea por su identificador. */
  getById(id: number): Observable<Task> {
    return this.http.get<Task>(`${this.url}/${id}`);
  }

  /** Crea una nueva tarea y devuelve la entidad creada con su Id asignado. */
  create(dto: CreateTaskDto): Observable<Task> {
    return this.http.post<Task>(this.url, dto);
  }

  /** Actualiza todos los campos de una tarea existente (reemplazo completo). */
  update(id: number, dto: UpdateTaskDto): Observable<Task> {
    return this.http.put<Task>(`${this.url}/${id}`, dto);
  }

  /**
   * Cambia únicamente el estado de una tarea.
   * Usado por el tablero Kanban al soltar una tarjeta en otra columna.
   */
  updateStatus(id: number, dto: UpdateTaskStatusDto): Observable<void> {
    return this.http.patch<void>(`${this.url}/${id}/status`, dto);
  }

  /** Obtiene el resumen estadístico para el Dashboard. */
  getSummary(): Observable<SummaryDto> {
    return this.http.get<SummaryDto>(`${this.url}/summary`);
  }
}
