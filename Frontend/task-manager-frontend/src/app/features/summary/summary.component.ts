import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Chart } from 'chart.js/auto';
import { TaskService } from '../../core/services/task.service';
import { SummaryDto } from '../../shared/models/summary.model';

/**
 * Dashboard de estadísticas de OfiTask.
 *
 * Muestra:
 * - KPI cards con totales por estado.
 * - Gráfico de línea con tendencia de creación de tareas (últimos 30 días).
 * - Gráfico doughnut con distribución porcentual por estado.
 * - Tablas de detalle con barras de progreso para estado y prioridad.
 *
 * Las gráficas se crean con Chart.js puro (sin wrapper) usando `document.getElementById`
 * dentro de un setTimeout para garantizar que el bloque @if ya renderizó los canvas.
 */
@Component({
  selector: 'app-summary',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './summary.component.html',
  styleUrl: './summary.component.scss'
})
export class SummaryComponent implements OnInit, OnDestroy {
  summary?: SummaryDto;
  loading = false;
  error   = '';

  private tendenciaChart?: Chart;
  private estadoChart?: Chart;

  private readonly estadoConfig: Partial<Record<string, { label: string; color: string }>> = {
    Pendiente:  { label: 'Pendiente',   color: '#92400E' },
    EnProgreso: { label: 'En Progreso', color: '#1E40AF' },
    Completada: { label: 'Completada',  color: '#065F46' }
  };

  private readonly prioridadConfig: Partial<Record<string, { label: string; color: string }>> = {
    Baja:  { label: 'Baja',  color: '#374151' },
    Media: { label: 'Media', color: '#1E40AF' },
    Alta:  { label: 'Alta',  color: '#991B1B' }
  };

  constructor(private taskService: TaskService) {}

  ngOnInit(): void {
    this.loading = true;
    this.taskService.getSummary().subscribe({
      next: data => {
        this.summary = data;
        this.loading = false;
        // setTimeout asegura que Angular haya renderizado el bloque @if
        // antes de intentar obtener los canvas por ID.
        setTimeout(() => this.initCharts(), 0);
      },
      error: () => { this.error = 'Error al cargar el resumen.'; this.loading = false; }
    });
  }

  /** Destruye las instancias de Chart.js para liberar memoria al abandonar la vista. */
  ngOnDestroy(): void {
    this.tendenciaChart?.destroy();
    this.estadoChart?.destroy();
  }

  private initCharts(): void {
    if (!this.summary) return;
    this.buildTendenciaChart();
    this.buildEstadoChart();
  }

  /**
   * Construye el gráfico de línea con área de la tendencia diaria.
   * Las etiquetas del eje X muestran solo día/mes para no saturar el espacio.
   */
  private buildTendenciaChart(): void {
    const canvas = document.getElementById('tendenciaChart') as HTMLCanvasElement | null;
    if (!canvas || !this.summary) return;

    this.tendenciaChart?.destroy();

    const labels = this.summary.tendenciaDiaria.map(d => {
      const [, mes, dia] = d.fecha.split('-');
      return `${dia}/${mes}`;
    });
    const data = this.summary.tendenciaDiaria.map(d => d.cantidad);

    this.tendenciaChart = new Chart(canvas, {
      type: 'line',
      data: {
        labels,
        datasets: [{
          label: 'Tareas creadas',
          data,
          borderColor:       '#0090FF',
          backgroundColor:   'rgba(0, 144, 255, 0.08)',
          fill:              true,
          tension:           0.4,
          pointBackgroundColor: '#0090FF',
          pointBorderColor:  '#fff',
          pointBorderWidth:  2,
          pointRadius:       4,
          pointHoverRadius:  6,
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false },
          tooltip: {
            callbacks: {
              title: (items) => {
                const idx = items[0].dataIndex;
                return this.summary?.tendenciaDiaria[idx]?.fecha ?? '';
              }
            }
          }
        },
        scales: {
          y: {
            beginAtZero: true,
            ticks:  { stepSize: 1, precision: 0 },
            grid:   { color: '#D1E9FF' },
            border: { display: false }
          },
          x: {
            grid:  { display: false },
            ticks: { maxTicksLimit: 10, maxRotation: 0 }
          }
        }
      }
    });
  }

  /** Construye el gráfico doughnut de distribución por estado. */
  private buildEstadoChart(): void {
    const canvas = document.getElementById('estadoChart') as HTMLCanvasElement | null;
    if (!canvas || !this.summary) return;

    this.estadoChart?.destroy();

    const orden  = ['Pendiente', 'EnProgreso', 'Completada'];
    const labels = ['Pendiente', 'En Progreso', 'Completada'];
    const data   = orden.map(k => this.summary!.porEstado[k] ?? 0);

    this.estadoChart = new Chart(canvas, {
      type: 'doughnut',
      data: {
        labels,
        datasets: [{
          data,
          backgroundColor: ['#F59E0B', '#0090FF', '#10B981'],
          borderColor:     ['#FFFFFF', '#FFFFFF', '#FFFFFF'],
          borderWidth:     3,
          hoverOffset:     6,
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        cutout: '68%',
        plugins: {
          legend: {
            position: 'bottom',
            labels: { padding: 16, font: { size: 12 }, usePointStyle: true, pointStyleWidth: 10 }
          },
          tooltip: {
            callbacks: {
              label: (ctx) => ` ${ctx.label}: ${ctx.parsed} (${
                this.summary!.totalTareas > 0
                  ? Math.round((ctx.parsed / this.summary!.totalTareas) * 100)
                  : 0
              }%)`
            }
          }
        }
      }
    });
  }

  /** Calcula el porcentaje de un valor sobre el total de tareas. */
  porcentaje(valor: number): number {
    if (!this.summary || this.summary.totalTareas === 0) return 0;
    return Math.round((valor / this.summary.totalTareas) * 100);
  }

  estadoEntries(): { key: string; val: number }[] {
    if (!this.summary) return [];
    return Object.entries(this.summary.porEstado).map(([key, val]) => ({ key, val }));
  }

  prioridadEntries(): { key: string; val: number }[] {
    if (!this.summary) return [];
    return Object.entries(this.summary.porPrioridad).map(([key, val]) => ({ key, val }));
  }

  /** Devuelve label y color para un estado, con fallback para claves desconocidas. */
  estadoInfo(key: string): { label: string; color: string } {
    return this.estadoConfig[key] ?? { label: key, color: '#6B7280' };
  }

  /** Devuelve label y color para una prioridad, con fallback para claves desconocidas. */
  prioridadInfo(key: string): { label: string; color: string } {
    return this.prioridadConfig[key] ?? { label: key, color: '#6B7280' };
  }
}
