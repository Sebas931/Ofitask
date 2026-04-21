import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CdkDragDrop, DragDropModule, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { TaskService } from '../../core/services/task.service';
import { Task, TaskStatus } from '../../shared/models/task.model';

/** Modelo interno que agrupa las tareas de una columna del tablero. */
interface Columna {
  estado: TaskStatus;
  label: string;
  /** Array mutable que CDK drag-drop usa como fuente de datos para transferencias entre listas. */
  tareas: Task[];
}

/**
 * Tablero Kanban principal de OfiTask.
 *
 * Responsabilidades:
 * - Cargar todas las tareas activas desde la API al inicializar.
 * - Distribuirlas en 3 columnas (Pendiente / En Progreso / Completada).
 * - Aplicar filtros en tiempo real por responsable y rango de fecha estimada de cierre.
 * - Sincronizar cambios de estado vía drag-and-drop con la API (PATCH /status),
 *   usando actualización optimista con rollback en caso de error.
 */
@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule, DragDropModule],
  templateUrl: './task-list.component.html',
  styleUrl: './task-list.component.scss'
})
export class TaskListComponent implements OnInit {
  /** Colección maestra; siempre contiene todas las tareas sin filtrar. */
  private allTasks: Task[] = [];

  loading = false;
  error   = '';

  filtroResponsable = '';
  filtroFechaDesde  = '';
  filtroFechaHasta  = '';

  columnas: Columna[] = [
    { estado: 'Pendiente',  label: 'Pendiente',   tareas: [] },
    { estado: 'EnProgreso', label: 'En Progreso',  tareas: [] },
    { estado: 'Completada', label: 'Completada',   tareas: [] },
  ];

  /** IDs de los cdkDropList, usados por [cdkDropListConnectedTo] para habilitar transferencias. */
  readonly dropListIds = ['Pendiente', 'EnProgreso', 'Completada'];

  constructor(private taskService: TaskService) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  /** Carga todas las tareas desde la API y distribuye en columnas aplicando los filtros activos. */
  loadTasks(): void {
    this.loading = true;
    this.error   = '';
    this.taskService.getAll().subscribe({
      next: tasks => {
        this.allTasks = tasks;
        this.aplicarFiltros();
        this.loading = false;
      },
      error: () => {
        this.error   = 'Error al cargar las tareas. Verifica que la API esté corriendo.';
        this.loading = false;
      }
    });
  }

  /**
   * Filtra `allTasks` según los criterios activos y redistribuye en las columnas.
   * Se llama cada vez que cambia un filtro (ngModelChange) y al cargar las tareas.
   *
   * Comportamiento de filtro por fecha: si se activa cualquier límite de fecha,
   * las tareas sin `fechaEstimadaCierre` quedan excluidas.
   */
  aplicarFiltros(): void {
    const filtradas = this.allTasks.filter(t => {
      if (this.filtroResponsable &&
          !t.responsable.toLowerCase().includes(this.filtroResponsable.toLowerCase())) {
        return false;
      }
      if (this.filtroFechaDesde || this.filtroFechaHasta) {
        const fechaTask = t.fechaEstimadaCierre ? t.fechaEstimadaCierre.split('T')[0] : null;
        if (!fechaTask) return false;
        if (this.filtroFechaDesde && fechaTask < this.filtroFechaDesde) return false;
        if (this.filtroFechaHasta && fechaTask > this.filtroFechaHasta) return false;
      }
      return true;
    });

    this.columnas[0].tareas = filtradas.filter(t => t.estado === 'Pendiente');
    this.columnas[1].tareas = filtradas.filter(t => t.estado === 'EnProgreso');
    this.columnas[2].tareas = filtradas.filter(t => t.estado === 'Completada');
  }

  /** Limpia todos los filtros y recalcula las columnas. */
  limpiarFiltros(): void {
    this.filtroResponsable = '';
    this.filtroFechaDesde  = '';
    this.filtroFechaHasta  = '';
    this.aplicarFiltros();
  }

  /** Suma total de tareas visibles tras aplicar los filtros. */
  get totalFiltradas(): number {
    return this.columnas.reduce((acc, col) => acc + col.tareas.length, 0);
  }

  /**
   * Maneja el evento de soltar una tarjeta en una columna.
   *
   * Si el drop es dentro de la misma columna, reordena localmente.
   * Si es entre columnas distintas, aplica una actualización optimista:
   * mueve la tarjeta en memoria de inmediato y llama a la API.
   * Si la API falla, revierte el movimiento y muestra el error.
   */
  onDrop(event: CdkDragDrop<Task[]>, targetEstado: TaskStatus): void {
    if (event.previousContainer === event.container) {
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
      return;
    }

    const task         = event.previousContainer.data[event.previousIndex];
    const estadoAnterior = task.estado;

    task.estado = targetEstado;
    const taskInAll = this.allTasks.find(t => t.id === task.id);
    if (taskInAll) taskInAll.estado = targetEstado;

    transferArrayItem(
      event.previousContainer.data,
      event.container.data,
      event.previousIndex,
      event.currentIndex
    );

    this.taskService.updateStatus(task.id, { estado: targetEstado }).subscribe({
      error: () => {
        transferArrayItem(event.container.data, event.previousContainer.data, event.currentIndex, event.previousIndex);
        task.estado = estadoAnterior;
        if (taskInAll) taskInAll.estado = estadoAnterior;
        this.error = 'Error al actualizar el estado.';
      }
    });
  }

  /** Devuelve la clase CSS del badge de prioridad correspondiente. */
  badgePrioridad(prioridad: string): string {
    const map: Record<string, string> = { Baja: 'badge-baja', Media: 'badge-media', Alta: 'badge-alta' };
    return `badge ${map[prioridad] ?? ''}`;
  }

  /** Retorna true si la fecha ya pasó (hoy no se considera vencida). */
  estaVencida(fechaStr?: string): boolean {
    if (!fechaStr) return false;
    const hoy = new Date();
    hoy.setHours(0, 0, 0, 0);
    const fecha = new Date(fechaStr);
    fecha.setHours(0, 0, 0, 0);
    return fecha < hoy;
  }
}
