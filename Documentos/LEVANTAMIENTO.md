# Levantamiento del Proyecto – Gestión de Tareas

**Proyecto:** OfiTask  
**Prueba:** Full Stack Senior  
**Stack:** Angular 17 · .NET 8 · SQL Server 2022  
**Fecha inicial:** 2026-04-21  
**Última actualización:** 2026-04-21

---

## 1. Contexto y objetivo

Desarrollar una aplicación web de gestión de tareas para un equipo interno. La solución debe ser funcional end-to-end, con buenas prácticas de arquitectura y calidad de código.

---

## 2. Modelo de dominio

### Entidad: Tarea

| Campo               | Tipo           | Restricciones                            |
|---------------------|----------------|------------------------------------------|
| Id                  | int            | PK, Identity                             |
| Titulo              | nvarchar(200)  | Requerido                                |
| Descripcion         | nvarchar(max)  | Opcional                                 |
| Estado              | int (enum)     | 0=Pendiente, 1=EnProgreso, 2=Completada |
| Prioridad           | int (enum)     | 0=Baja, 1=Media, 2=Alta                 |
| FechaCreacion       | datetime2      | Default: GETUTCDATE()                    |
| FechaEstimadaCierre | datetime2      | Nullable                                 |
| Responsable         | nvarchar(100)  | Requerido                                |
| Activa              | bit            | Default: 1 (soft delete)                 |

---

## 3. Historias de usuario

### Épica 1: Gestión de tareas

---

**HU-01 – Tablero Kanban de tareas**
**Como** miembro del equipo,
**quiero** ver todas las tareas organizadas en columnas por estado,
**para** tener visibilidad visual del trabajo pendiente, en curso y completado.

**Criterios de aceptación:**
- Las tareas se muestran en 3 columnas: Pendiente / En Progreso / Completada
- Cada tarjeta muestra: Título, Responsable, Prioridad (badge), Fecha estimada de cierre
- Las fechas vencidas se resaltan en rojo (solo en columnas no-Completada)
- El tablero se carga al entrar a la pantalla principal (`/tareas`)

> **Mejora implementada:** Se reemplazó la tabla original por un tablero Kanban visual con drag-and-drop usando Angular CDK.

---

**HU-02 – Filtrar tareas**
**Como** miembro del equipo,
**quiero** filtrar las tareas por responsable y rango de fecha estimada de cierre,
**para** encontrar rápidamente las tareas que me interesan.

**Criterios de aceptación:**
- Existe un campo de texto para filtrar por nombre del responsable (búsqueda parcial)
- Existen dos selectores de fecha para definir un rango de cierre estimado (desde / hasta)
- Los filtros se aplican en tiempo real sin recargar la página
- Existe botón "Limpiar filtros" para restablecer la vista completa
- Las tareas sin fecha quedan excluidas al activar un filtro de fecha

> **Mejora implementada:** Se agregaron filtros por responsable y rango de fecha (reemplaza el filtro por estado original, que queda implícito en la estructura de columnas del Kanban).

---

**HU-03 – Ver detalle de una tarea**
**Como** miembro del equipo,
**quiero** ver todos los datos de una tarea específica,
**para** conocer su descripción completa y fechas.

**Criterios de aceptación:**
- Desde cada tarjeta del Kanban se puede acceder al formulario de edición con todos los datos
- Se muestran todos los campos del modelo

---

**HU-04 – Crear tarea**
**Como** miembro del equipo,
**quiero** crear una nueva tarea,
**para** registrar trabajo pendiente en el sistema.

**Criterios de aceptación:**
- Formulario con campos: Título (requerido), Descripción, Estado, Prioridad, Fecha estimada de cierre, Responsable (requerido)
- Validación en frontend (Reactive Forms) y backend (DataAnnotations + ModelState)
- Al guardar exitosamente, redirige al tablero y la tarea aparece en la columna correspondiente
- Mensajes de error visibles por campo al tocar y salir sin completar

---

**HU-05 – Editar tarea**
**Como** miembro del equipo,
**quiero** editar los datos de una tarea existente,
**para** corregir información o actualizar detalles.

**Criterios de aceptación:**
- El formulario se pre-carga con los datos actuales de la tarea
- El mismo componente `TaskFormComponent` detecta si está en modo creación o edición por la URL
- Se pueden modificar todos los campos incluyendo el flag `Activa`
- Al guardar, los cambios se reflejan en el tablero

---

**HU-06 – Cambiar estado de una tarea mediante drag-and-drop**
**Como** miembro del equipo,
**quiero** mover tarjetas entre columnas arrastrándolas,
**para** reflejar el avance del trabajo de forma visual e intuitiva.

**Criterios de aceptación:**
- Se puede arrastrar una tarjeta de una columna a otra
- Al soltar, el nuevo estado se persiste en la base de datos vía `PATCH /api/tasks/{id}/status`
- La UI muestra el cambio de inmediato (actualización optimista)
- Si la API falla, la tarjeta vuelve a su columna original y se muestra un mensaje de error
- La zona de destino se resalta visualmente mientras se arrastra

> **Mejora implementada:** Se reemplazó el botón de avance cíclico por drag-and-drop con Angular CDK, más intuitivo y visualmente coherente con el Kanban.

---

### Épica 2: Resumen y métricas

---

**HU-07 – Dashboard con gráficas**
**Como** líder del equipo,
**quiero** ver métricas visuales del estado del trabajo,
**para** tomar decisiones informadas sobre la carga del equipo.

**Criterios de aceptación:**
- Se muestran KPI cards con total de tareas y conteo por cada estado
- Gráfico de línea con tendencia de creación de tareas en los últimos 30 días (días sin actividad muestran 0)
- Gráfico doughnut con distribución porcentual por estado (Pendiente / En Progreso / Completada)
- Tablas de detalle con barras de progreso para estado y prioridad con porcentajes
- Los datos provienen de un único endpoint `GET /api/tasks/summary`

> **Mejora implementada:** Se agregaron gráficas interactivas con Chart.js (línea y doughnut) y KPI cards, reemplazando las barras de progreso simples originales.

---

## 4. Arquitectura técnica

### Backend – .NET 8 (Clean Architecture simplificada)

```
TaskManager.API
│  Controllers/TasksController.cs      → Endpoints REST
│  Middleware/ErrorHandlingMiddleware.cs → Manejo global de excepciones
│  Properties/launchSettings.json      → Entorno Development + puerto 5000
│  Program.cs                          → DI, CORS, Swagger, pipeline
│
TaskManager.Application
│  DTOs/                               → CreateTaskDto, UpdateTaskDto,
│                                         UpdateTaskStatusDto, TaskResponseDto,
│                                         SummaryDto, TendenciaDiariaDto
│  Interfaces/ITaskRepository.cs
│  Interfaces/ITaskService.cs
│  Services/TaskService.cs
│
TaskManager.Domain
│  Entities/TaskItem.cs
│  Enums/TaskItemStatus.cs             → Pendiente=0, EnProgreso=1, Completada=2
│  Enums/TaskItemPriority.cs           → Baja=0, Media=1, Alta=2
│
TaskManager.Infrastructure
   Data/AppDbContext.cs
   Repositories/TaskRepository.cs
```

**Flujo de dependencias:**
```
API → Application → Domain
           ↑
    Infrastructure
```

### Endpoints API REST

| Método | Ruta                     | HU    | Descripción                                  |
|--------|--------------------------|-------|----------------------------------------------|
| GET    | `/api/tasks`             | HU-01 | Listar tareas activas. Filtro: `?estado=`    |
| GET    | `/api/tasks/{id}`        | HU-03 | Obtener tarea por Id                         |
| POST   | `/api/tasks`             | HU-04 | Crear tarea                                  |
| PUT    | `/api/tasks/{id}`        | HU-05 | Actualizar tarea completa                    |
| PATCH  | `/api/tasks/{id}/status` | HU-06 | Cambiar solo el estado (usado por el Kanban) |
| GET    | `/api/tasks/summary`     | HU-07 | Métricas + tendencia 30 días para Dashboard  |

### Frontend – Angular 17 Standalone

```
src/app/
├── app.config.ts              → provideRouter, provideHttpClient, provideAnimations
├── app.routes.ts              → Rutas SPA
├── app.component.*            → Navbar + router-outlet
├── core/services/
│   └── task.service.ts        → Único punto de acceso HTTP a la API
├── shared/models/
│   ├── task.model.ts          → Task, CreateTaskDto, UpdateTaskDto, UpdateTaskStatusDto
│   └── summary.model.ts       → SummaryDto, TendenciaDiaria
└── features/
    ├── task-list/             → HU-01, HU-02, HU-06 (Kanban + filtros + drag-drop)
    ├── task-form/             → HU-04, HU-05 (crear y editar)
    └── summary/               → HU-07 (dashboard con Chart.js)
```

### Base de datos – SQL Server 2022 (Docker)

| Script | Contenido |
|---|---|
| `01_create_tables.sql` | Crea `TaskManagerDB` y tabla `Tareas` con CHECK constraints |
| `02_seed_data.sql` | Inserta 10 registros de ejemplo (idempotente) |
| `03_views_and_procedures.sql` | Vista `vw_TareaResumen` y SP `sp_ObtenerResumen` |

> El endpoint `/summary` usa LINQ en C# (no el SP) para calcular la tendencia diaria de los últimos 30 días con mayor flexibilidad.

---

## 5. Criterios de evaluación

| Criterio                | Peso |
|-------------------------|------|
| Cumplimiento funcional  | 30%  |
| Arquitectura y diseño   | 25%  |
| Calidad de código       | 20%  |
| Uso de IA con criterio  | 15%  |
| Entrega y documentación | 10%  |

---

## 6. Entregables

### Obligatorios
- [x] Repositorio GitHub — https://github.com/Sebas931/Ofitask
- [x] Scripts SQL en el repositorio (`Backend/SQL/`)
- [x] README unificado con instrucciones, decisiones técnicas y uso de IA
- [x] Swagger habilitado — `http://localhost:5000/swagger`
- [ ] Demo funcional (video ≤5 min o en vivo)

### Deseables
- [x] Swagger habilitado
- [x] Docker / docker-compose (SQL Server)
- [x] Documentación técnica completa (`DOCUMENTACION_TECNICA.md`)
- [x] Código documentado (XML docs en C#, JSDoc en TypeScript)
- [ ] Paginación en listado
- [ ] Búsqueda por texto en título

---

## 7. Plan de implementación

| Fase | Tarea                                            | HU cubierta       | Estado |
|------|--------------------------------------------------|-------------------|--------|
| 1    | Scripts SQL (tabla + seed + vista + SP)          | Base de datos     | ✅     |
| 2    | Estructura .NET + Domain + DbContext             | Arquitectura      | ✅     |
| 3    | Repository + Application Service + DTOs          | HU-01..06         | ✅     |
| 4    | Controllers + validaciones + Swagger             | HU-01..07         | ✅     |
| 5    | Angular – task.service + modelos                 | Base frontend     | ✅     |
| 6    | Angular – Tablero Kanban con CDK drag-drop       | HU-01, HU-06      | ✅     |
| 7    | Angular – Filtros por responsable y fecha        | HU-02             | ✅     |
| 8    | Angular – task-form (crear / editar)             | HU-04, HU-05      | ✅     |
| 9    | Angular – Dashboard con Chart.js                 | HU-07             | ✅     |
| 10   | launchSettings.json + Swagger en Development     | Infraestructura   | ✅     |
| 11   | Documentación XML (C#) y JSDoc (TypeScript)      | Calidad de código | ✅     |
| 12   | README unificado + DOCUMENTACION_TECNICA.md      | Documentación     | ✅     |
| 13   | Repositorio GitHub                               | Entrega           | ✅     |

---

## 8. Mejoras implementadas sobre el alcance original

| Mejora | Descripción | Impacto |
|---|---|---|
| **Tablero Kanban** | Reemplazó la tabla por 3 columnas con drag-and-drop (Angular CDK) | HU-01, HU-06 |
| **Filtros ampliados** | Filtro por responsable + rango de fecha estimada (antes solo por estado) | HU-02 |
| **Actualización optimista** | Al mover tarjeta, la UI actualiza inmediatamente y revierte si la API falla | HU-06 |
| **Gráficas interactivas** | Chart.js: línea de tendencia 30 días + doughnut de distribución por estado | HU-07 |
| **Tendencia diaria en API** | Nuevo DTO `TendenciaDiariaDto` y cálculo en `GetSummaryAsync()` | Backend |
| **Swagger operativo** | `launchSettings.json` con `ASPNETCORE_ENVIRONMENT=Development` | Infraestructura |
| **Documentación completa** | XML docs (C#), JSDoc (TS) y `DOCUMENTACION_TECNICA.md` en la raíz | Calidad |
| **README unificado** | Un solo README en la raíz del repositorio con toda la información | Entrega |
