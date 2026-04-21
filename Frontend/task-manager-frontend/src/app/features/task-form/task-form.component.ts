import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { TaskService } from '../../core/services/task.service';

/**
 * Formulario reactivo de creación y edición de tareas.
 *
 * El modo se determina automáticamente al leer el parámetro de ruta `:id`:
 * - Sin `:id` → modo creación (POST /api/tasks).
 * - Con `:id`  → modo edición (PUT /api/tasks/:id); precarga los datos de la tarea.
 *
 * Al guardar correctamente, redirige al tablero (/tareas).
 */
@Component({
  selector: 'app-task-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './task-form.component.html',
  styleUrl: './task-form.component.scss'
})
export class TaskFormComponent implements OnInit {
  form!: FormGroup;
  /** true cuando se está editando una tarea existente. */
  isEdit  = false;
  taskId?: number;
  loading = false;
  saving  = false;
  error   = '';

  readonly estadoOpciones    = ['Pendiente', 'EnProgreso', 'Completada'];
  readonly prioridadOpciones = ['Baja', 'Media', 'Alta'];

  constructor(
    private fb:          FormBuilder,
    private taskService: TaskService,
    private router:      Router,
    private route:       ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.buildForm();
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit = true;
      this.taskId = +id;
      this.loadTask(this.taskId);
    }
  }

  /** Construye el FormGroup con valores por defecto y validaciones. */
  private buildForm(): void {
    this.form = this.fb.group({
      titulo:              ['', [Validators.required, Validators.maxLength(200)]],
      descripcion:         [''],
      estado:              ['Pendiente', Validators.required],
      prioridad:           ['Media',     Validators.required],
      responsable:         ['', [Validators.required, Validators.maxLength(100)]],
      fechaEstimadaCierre: [''],
      activa:              [true]
    });
  }

  /**
   * Precarga los datos de la tarea en el formulario.
   * La fecha se trunca a "yyyy-MM-dd" porque el input[type=date] no acepta la hora.
   */
  private loadTask(id: number): void {
    this.loading = true;
    this.taskService.getById(id).subscribe({
      next: task => {
        this.form.patchValue({
          ...task,
          fechaEstimadaCierre: task.fechaEstimadaCierre
            ? task.fechaEstimadaCierre.substring(0, 10)
            : ''
        });
        this.loading = false;
      },
      error: () => {
        this.error   = 'No se pudo cargar la tarea.';
        this.loading = false;
      }
    });
  }

  /** Acceso directo a los controles del formulario para simplificar el template. */
  get f() { return this.form.controls; }

  /** Retorna true si el campo fue tocado y tiene errores de validación. */
  isInvalid(field: string): boolean {
    const ctrl = this.form.get(field);
    return !!(ctrl?.invalid && ctrl?.touched);
  }

  /**
   * Envía el formulario.
   * Si hay errores de validación, marca todos los campos como tocados para mostrar mensajes.
   * `fechaEstimadaCierre` vacío se convierte en undefined para no enviar string vacío a la API.
   */
  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    this.error  = '';

    const value = this.form.value;
    const dto   = { ...value, fechaEstimadaCierre: value.fechaEstimadaCierre || undefined };

    const op = this.isEdit
      ? this.taskService.update(this.taskId!, dto)
      : this.taskService.create(dto);

    op.subscribe({
      next:  () => this.router.navigate(['/tareas']),
      error: () => { this.error = 'Error al guardar la tarea. Intenta de nuevo.'; this.saving = false; }
    });
  }

  /** Devuelve la etiqueta legible del estado (EnProgreso → "En Progreso"). */
  estadoLabel(estado: string): string {
    return estado === 'EnProgreso' ? 'En Progreso' : estado;
  }
}
