import { Routes } from '@angular/router';
import { TaskListComponent } from './features/task-list/task-list.component';
import { TaskFormComponent } from './features/task-form/task-form.component';
import { SummaryComponent } from './features/summary/summary.component';

export const routes: Routes = [
  { path: '', redirectTo: 'tareas', pathMatch: 'full' },
  { path: 'tareas', component: TaskListComponent },
  { path: 'tareas/nueva', component: TaskFormComponent },
  { path: 'tareas/:id/editar', component: TaskFormComponent },
  { path: 'resumen', component: SummaryComponent },
  { path: '**', redirectTo: 'tareas' }
];
