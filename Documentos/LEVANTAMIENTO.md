# Levantamiento del Proyecto – Gestión de Tareas

**Proyecto:** Task Manager  
**Prueba:** Full Stack Senior  
**Stack:** Angular 16+ · .NET 8+ · SQL Server  
**Fecha:** 2026-04-21  

---

## 1. Contexto y objetivo

Desarrollar una aplicación web de gestión de tareas para un equipo interno. La solución debe ser funcional end-to-end, con buenas prácticas de arquitectura y calidad de código.

---

## 2. Modelo de dominio

### Entidad: Tarea

| Campo               | Tipo           | Restricciones              |
|---------------------|----------------|----------------------------|
| Id                  | int            | PK, Identity               |
| Titulo              | nvarchar(200)  | Requerido                  |
| Descripcion         | nvarchar(max)  | Opcional                   |
| Estado              | int (enum)     | 0=Pendiente, 1=En Progreso, 2=Completada |
| Prioridad           | int (enum)     | 0=Baja, 1=Media, 2=Alta    |
| FechaCreacion       | datetime       | Default: GETDATE()         |
| FechaEstimadaCierre | datetime       | Nullable                   |
| Responsable         | nvarchar(100)  | Requerido                  |
| Activa              | bit            | Default: 1                 |

---

## 3. Historias de usuario

### Épica 1: Gestión de tareas

---

**HU-01 – Listar tareas**  
**Como** miembro del equipo,  
**quiero** ver todas las tareas del sistema,  
**para** tener visibilidad del trabajo pendiente y en curso.

**Criterios de aceptación:**
- Se muestran todas las tareas activas en una tabla/lista
- Cada fila muestra: Título, Responsable, Estado, Prioridad, Fecha estimada de cierre
- El listado se carga al entrar a la pantalla principal

---

**HU-02 – Filtrar tareas por estado**  
**Como** miembro del equipo,  
**quiero** filtrar las tareas por su estado (Pendiente / En Progreso / Completada),  
**para** enfocarme en las tareas que me interesan.

**Criterios de aceptación:**
- Existe un selector/botones para filtrar por estado
- Al seleccionar un estado, la lista se actualiza mostrando solo las tareas de ese estado
- Existe opción "Todas" para quitar el filtro

---

**HU-03 – Ver detalle de una tarea**  
**Como** miembro del equipo,  
**quiero** ver todos los datos de una tarea específica,  
**para** conocer su descripción completa y fechas.

**Criterios de aceptación:**
- Al hacer clic en una tarea se puede ver toda su información
- Se muestran todos los campos del modelo

---

**HU-04 – Crear tarea**  
**Como** miembro del equipo,  
**quiero** crear una nueva tarea,  
**para** registrar trabajo pendiente en el sistema.

**Criterios de aceptación:**
- Formulario con campos: Título (requerido), Descripción, Estado, Prioridad, Fecha estimada de cierre, Responsable (requerido)
- Validación en frontend y backend
- Al guardar exitosamente, la tarea aparece en el listado
- Mensaje de confirmación al crear

---

**HU-05 – Editar tarea**  
**Como** miembro del equipo,  
**quiero** editar los datos de una tarea existente,  
**para** corregir información o actualizar detalles.

**Criterios de aceptación:**
- El formulario se pre-carga con los datos actuales de la tarea
- Se pueden modificar todos los campos
- Al guardar, los cambios se reflejan en el listado
- Mensaje de confirmación al actualizar

---

**HU-06 – Cambiar estado de una tarea**  
**Como** miembro del equipo,  
**quiero** cambiar el estado de una tarea rápidamente,  
**para** reflejar el avance sin necesidad de editar todo el formulario.

**Criterios de aceptación:**
- Desde el listado se puede cambiar el estado directamente (ej. dropdown o botón)
- El cambio se persiste en la base de datos
- La UI refleja el nuevo estado inmediatamente

---

### Épica 2: Resumen y métricas

---

**HU-07 – Ver dashboard de resumen**  
**Como** líder del equipo,  
**quiero** ver métricas resumidas de las tareas,  
**para** conocer el estado general del trabajo del equipo.

**Criterios de aceptación:**
- Se muestra el total de tareas
- Se muestra el conteo por estado (Pendiente, En Progreso, Completada)
- Se muestra el conteo por prioridad (Baja, Media, Alta)
- Los datos se obtienen desde un endpoint dedicado de resumen

---

## 4. Arquitectura técnica

### Backend – .NET 8

```
TaskManager/
├── TaskManager.API/
│   ├── Controllers/
│   │   ├── TasksController.cs
│   │   └── SummaryController.cs
│   ├── DTOs/
│   │   ├── CreateTaskDto.cs
│   │   ├── UpdateTaskDto.cs
│   │   ├── TaskResponseDto.cs
│   │   └── SummaryDto.cs
│   └── Program.cs
├── TaskManager.Application/
│   ├── Interfaces/
│   │   └── ITaskService.cs
│   └── Services/
│       └── TaskService.cs
├── TaskManager.Domain/
│   ├── Entities/
│   │   └── TaskItem.cs
│   └── Enums/
│       ├── TaskStatus.cs
│       └── TaskPriority.cs
└── TaskManager.Infrastructure/
    ├── Data/
    │   └── AppDbContext.cs
    └── Repositories/
        └── TaskRepository.cs
```

### Endpoints API REST

| Método | Ruta                          | HU   | Descripción                   |
|--------|-------------------------------|------|-------------------------------|
| GET    | `/api/tasks`                  | HU-01| Listar (filtro `?estado=`)    |
| GET    | `/api/tasks/{id}`             | HU-03| Obtener por Id                |
| POST   | `/api/tasks`                  | HU-04| Crear tarea                   |
| PUT    | `/api/tasks/{id}`             | HU-05| Actualizar tarea              |
| PATCH  | `/api/tasks/{id}/status`      | HU-06| Cambiar estado                |
| GET    | `/api/tasks/summary`          | HU-07| Métricas de resumen           |

### Frontend – Angular 16+

```
src/app/
├── core/
│   └── services/
│       └── task.service.ts
├── shared/
│   └── models/
│       ├── task.model.ts
│       └── summary.model.ts
├── features/
│   ├── task-list/
│   │   └── task-list.component.ts
│   ├── task-form/
│   │   └── task-form.component.ts
│   └── summary/
│       └── summary.component.ts
└── app-routing.module.ts
```

### Base de datos – SQL Server

- Script DDL: creación de tabla `Tareas`
- Script DML: datos semilla (seed) con ~8 registros
- Vista: `vw_TareaResumen` para el endpoint de métricas

---

## 5. Criterios de evaluación

| Criterio                 | Peso |
|--------------------------|------|
| Cumplimiento funcional   | 30%  |
| Arquitectura y diseño    | 25%  |
| Calidad de código        | 20%  |
| Uso de IA con criterio   | 15%  |
| Entrega y documentación  | 10%  |

---

## 6. Entregables

### Obligatorios
- [ ] Repositorio GitHub – Backend
- [ ] Repositorio GitHub – Frontend
- [ ] Scripts SQL en el repositorio
- [ ] README con instrucciones, decisiones técnicas y uso de IA
- [ ] Demo funcional (video ≤5 min o en vivo)

### Deseables
- [ ] Swagger habilitado
- [ ] Docker / docker-compose
- [ ] Paginación en listado
- [ ] Búsqueda por texto

---

## 7. Plan de implementación

| Fase | Tarea                                      | HU cubierta     |
|------|--------------------------------------------|-----------------|
| 1    | Scripts SQL (tabla + seed + vista)         | Base de datos   |
| 2    | Estructura .NET + Domain + DbContext       | Arquitectura    |
| 3    | Repository + Application Service          | HU-01..06       |
| 4    | Controllers + DTOs + validaciones          | HU-01..07       |
| 5    | Angular – task.service + modelos           | Base frontend   |
| 6    | Angular – task-list + filtro              | HU-01, HU-02   |
| 7    | Angular – task-form (crear/editar)        | HU-04, HU-05   |
| 8    | Angular – cambio de estado rápido         | HU-06           |
| 9    | Angular – dashboard de resumen            | HU-07           |
| 10   | README + Swagger + ajustes finales        | Documentación   |
