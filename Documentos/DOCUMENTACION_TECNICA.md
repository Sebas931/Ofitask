# OfiTask — Documentación Técnica

## Tabla de contenido
1. [Descripción general](#1-descripción-general)
2. [Stack tecnológico](#2-stack-tecnológico)
3. [Arquitectura del sistema](#3-arquitectura-del-sistema)
4. [Estructura del proyecto](#4-estructura-del-proyecto)
5. [Configuración y ejecución](#5-configuración-y-ejecución)
6. [Base de datos](#6-base-de-datos)
7. [API Reference](#7-api-reference)
8. [Frontend](#8-frontend)
9. [Guía para agregar funcionalidades](#9-guía-para-agregar-funcionalidades)

---

## 1. Descripción general

**OfiTask** es una aplicación web full-stack de gestión de tareas que permite:

- Visualizar tareas en un tablero Kanban con drag-and-drop entre columnas de estado.
- Filtrar tareas por responsable y rango de fecha estimada de cierre.
- Crear y editar tareas con validación de formulario.
- Consultar un dashboard con KPIs, gráfico de tendencia de creación diaria y distribución por estado.

---

## 2. Stack tecnológico

| Capa | Tecnología | Versión |
|---|---|---|
| Frontend | Angular (Standalone) | 17 |
| Frontend UI | Angular CDK drag-drop | 17 |
| Frontend Charts | Chart.js | 4 |
| Backend | ASP.NET Core Web API | .NET 8 |
| ORM | Entity Framework Core | 8 |
| Base de datos | SQL Server | 2022 (Docker) |
| Contenedor BD | Docker Desktop | — |
| Documentación API | Swagger / OpenAPI | — |

---

## 3. Arquitectura del sistema

### Flujo general

```
Navegador (Angular 17)
        │  HTTP/JSON
        ▼
ASP.NET Core Web API  (:5000)
        │
   ┌────┴────┐
   │ Controllers │  ← Recibe requests, valida ModelState
   └────┬────┘
        │
   ┌────┴────┐
   │ Services  │  ← Lógica de negocio, mapeo DTO ↔ Entidad
   └────┬────┘
        │ ITaskRepository
   ┌────┴────────┐
   │ Repositories │  ← Consultas EF Core
   └────┬────────┘
        │
   SQL Server 2022 (Docker :1433)
```

### Capas del backend (Clean Architecture simplificada)

```
TaskManager.API
    └── Controllers, Middleware, Program.cs
         │ usa →
TaskManager.Application
    └── DTOs, Interfaces (ITaskRepository, ITaskService), Services
         │ usa →
TaskManager.Domain
    └── Entities (TaskItem), Enums (TaskItemStatus, TaskItemPriority)
         ↑ implementado por →
TaskManager.Infrastructure
    └── AppDbContext (EF Core), TaskRepository
```

**Regla clave:** Las dependencias solo fluyen hacia adentro. Domain no conoce a nadie. Application no referencia EF Core. Infrastructure implementa las interfaces de Application.

---

## 4. Estructura del proyecto

```
Prueba Ofima/
├── Backend/
│   ├── TaskManager.sln
│   ├── docker-compose.yml                   ← SQL Server en Docker
│   ├── TaskManager.Domain/
│   │   ├── Entities/TaskItem.cs             ← Entidad principal
│   │   └── Enums/
│   │       ├── TaskItemStatus.cs            ← Pendiente | EnProgreso | Completada
│   │       └── TaskItemPriority.cs          ← Baja | Media | Alta
│   ├── TaskManager.Application/
│   │   ├── DTOs/
│   │   │   ├── TaskResponseDto.cs
│   │   │   ├── CreateTaskDto.cs
│   │   │   ├── UpdateTaskDto.cs
│   │   │   ├── UpdateTaskStatusDto.cs
│   │   │   ├── SummaryDto.cs
│   │   │   └── TendenciaDiariaDto.cs
│   │   ├── Interfaces/
│   │   │   ├── ITaskRepository.cs
│   │   │   └── ITaskService.cs
│   │   └── Services/TaskService.cs
│   ├── TaskManager.Infrastructure/
│   │   ├── Data/AppDbContext.cs
│   │   └── Repositories/TaskRepository.cs
│   ├── TaskManager.API/
│   │   ├── Controllers/TasksController.cs
│   │   ├── Middleware/ErrorHandlingMiddleware.cs
│   │   ├── Program.cs
│   │   └── appsettings.json
│   └── SQL/
│       ├── 01_create_tables.sql
│       ├── 02_seed_data.sql
│       └── 03_views_and_procedures.sql
│
├── Frontend/task-manager-frontend/
│   └── src/app/
│       ├── app.config.ts                    ← Providers globales
│       ├── app.routes.ts                    ← Rutas SPA
│       ├── app.component.*                  ← Shell con navbar
│       ├── core/services/task.service.ts    ← Único punto de acceso a la API
│       ├── shared/models/
│       │   ├── task.model.ts
│       │   └── summary.model.ts
│       └── features/
│           ├── task-list/                   ← Tablero Kanban
│           ├── task-form/                   ← Crear / Editar tarea
│           └── summary/                     ← Dashboard con gráficas
│
└── DOCUMENTACION_TECNICA.md
```

---

## 5. Configuración y ejecución

### Prerrequisitos

| Herramienta | Verificar con |
|---|---|
| Docker Desktop | `docker --version` |
| .NET 8 SDK | `dotnet --version` |
| Node.js 18+ | `node --version` |
| Angular CLI | `ng version` |

### Paso 1 — Base de datos (Docker)

```bash
cd Backend
docker compose up -d
# Esperar ~15 segundos hasta que SQL Server arranque
```

Luego ejecutar los scripts en orden desde SSMS o cualquier cliente SQL:

```
1. SQL/01_create_tables.sql   ← Crea la BD y la tabla Tareas
2. SQL/02_seed_data.sql       ← Inserta 10 tareas de ejemplo (idempotente)
3. SQL/03_views_and_procedures.sql ← Vista y stored procedure opcionales
```

**Connection string** (en `Backend/TaskManager.API/appsettings.json`):
```
Server=localhost,1433;Database=TaskManagerDB;User Id=sa;Password=TaskManager@2024;TrustServerCertificate=True;
```

### Paso 2 — API .NET

```bash
cd Backend/TaskManager.API
dotnet restore
dotnet run
```

- API: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`

### Paso 3 — Frontend Angular

```bash
cd Frontend/task-manager-frontend
npm install
ng serve
```

- App: `http://localhost:4200`

---

## 6. Base de datos

### Tabla `Tareas`

| Columna | Tipo SQL | Descripción |
|---|---|---|
| `Id` | INT IDENTITY PK | Identificador autoincremental |
| `Titulo` | NVARCHAR(200) NOT NULL | Título de la tarea |
| `Descripcion` | NVARCHAR(MAX) NULL | Descripción extendida |
| `Estado` | INT NOT NULL | 0=Pendiente, 1=EnProgreso, 2=Completada |
| `Prioridad` | INT NOT NULL | 0=Baja, 1=Media, 2=Alta |
| `FechaCreacion` | DATETIME2 DEFAULT GETUTCDATE() | Timestamp de creación en UTC |
| `FechaEstimadaCierre` | DATETIME2 NULL | Fecha límite opcional |
| `Responsable` | NVARCHAR(100) NOT NULL | Nombre del responsable |
| `Activa` | BIT DEFAULT 1 | Soft-delete: 0 oculta la tarea |

### Objetos adicionales

| Objeto | Tipo | Descripción |
|---|---|---|
| `vw_TareaResumen` | Vista | Resumen de tareas agrupadas por estado |
| `sp_ObtenerResumen` | Stored Procedure | Devuelve conteos por estado y prioridad |

> El endpoint `/api/tasks/summary` usa LINQ en C# (no el SP) para mayor flexibilidad al calcular la tendencia diaria.

---

## 7. API Reference

**Base URL:** `http://localhost:5000/api/tasks`

Todos los endpoints devuelven y aceptan `application/json`. Los enums se serializan como strings.

---

### GET `/api/tasks`

Lista todas las tareas activas.

**Query params:**

| Param | Tipo | Requerido | Descripción |
|---|---|---|---|
| `estado` | string | No | Filtra por estado: `Pendiente`, `EnProgreso`, `Completada` |

**Respuesta 200:**
```json
[
  {
    "id": 1,
    "titulo": "Configurar servidor",
    "descripcion": "Instalar y configurar el servidor de producción",
    "estado": "EnProgreso",
    "prioridad": "Alta",
    "fechaCreacion": "2025-04-15T10:30:00Z",
    "fechaEstimadaCierre": "2025-05-30T00:00:00Z",
    "responsable": "Juan Pérez",
    "activa": true
  }
]
```

---

### GET `/api/tasks/{id}`

Obtiene una tarea por Id.

**Respuestas:** `200 OK` | `404 Not Found`

---

### POST `/api/tasks`

Crea una nueva tarea.

**Body:**
```json
{
  "titulo": "Nueva tarea",
  "descripcion": "Descripción opcional",
  "estado": "Pendiente",
  "prioridad": "Alta",
  "responsable": "Ana López",
  "fechaEstimadaCierre": "2025-06-15"
}
```

**Respuestas:** `201 Created` (con `Location` header) | `400 Bad Request`

---

### PUT `/api/tasks/{id}`

Actualiza completamente una tarea existente.

**Body:** igual al POST, más el campo `activa` (boolean).

**Respuestas:** `200 OK` | `404 Not Found` | `400 Bad Request`

---

### PATCH `/api/tasks/{id}/status`

Cambia únicamente el estado (usado por el Kanban al arrastrar tarjetas).

**Body:**
```json
{
  "estado": "Completada"
}
```

**Respuestas:** `204 No Content` | `404 Not Found` | `400 Bad Request`

---

### GET `/api/tasks/summary`

Devuelve resumen estadístico para el Dashboard.

**Respuesta 200:**
```json
{
  "totalTareas": 10,
  "porEstado": {
    "Pendiente": 4,
    "EnProgreso": 3,
    "Completada": 3
  },
  "porPrioridad": {
    "Baja": 2,
    "Media": 5,
    "Alta": 3
  },
  "tendenciaDiaria": [
    { "fecha": "2025-03-23", "cantidad": 0 },
    { "fecha": "2025-03-24", "cantidad": 2 },
    "... (30 entradas total)"
  ]
}
```

---

## 8. Frontend

### Rutas SPA

| Ruta | Componente | Descripción |
|---|---|---|
| `/` | — | Redirige a `/tareas` |
| `/tareas` | `TaskListComponent` | Tablero Kanban |
| `/tareas/nueva` | `TaskFormComponent` | Crear tarea |
| `/tareas/:id/editar` | `TaskFormComponent` | Editar tarea |
| `/resumen` | `SummaryComponent` | Dashboard |

### Convenciones de estilos

- Todos los colores provienen de variables CSS en `styles.scss` (`:root`). Nunca usar hex directamente en SCSS de componentes.
- Clases de badge: `badge-pendiente`, `badge-enprogreso`, `badge-completada`, `badge-baja`, `badge-media`, `badge-alta`.
- Clases de botón: `btn btn-primary`, `btn btn-ghost btn-sm`, etc.

### Tablero Kanban (`TaskListComponent`)

- Carga todas las tareas en `ngOnInit` (sin filtro de estado, para poblar las 3 columnas).
- Filtros aplicados en memoria (sin nueva llamada a la API) en `aplicarFiltros()`.
- Drag-and-drop con Angular CDK: al soltar en otra columna llama `PATCH /status` con **actualización optimista** (revierte si la API falla).

### Dashboard (`SummaryComponent`)

- Las gráficas se crean con Chart.js `v4` desde el ciclo `ngOnInit`.
- `setTimeout(..., 0)` garantiza que el bloque `@if (summary)` ya renderizó los `<canvas>` antes de inicializarlos.
- `ngOnDestroy` destruye las instancias de Chart para evitar memory leaks.

---

## 9. Guía para agregar funcionalidades

Seguir el flujo de capas de adentro hacia afuera:

1. **Domain** — Agregar campos a `TaskItem` o nuevos valores en los enums si aplica.
2. **Application (DTOs)** — Crear o actualizar los DTOs de entrada/salida.
3. **Application (Interfaces)** — Declarar el nuevo método en `ITaskRepository` e `ITaskService`.
4. **Application (Services)** — Implementar la lógica en `TaskService`.
5. **Infrastructure** — Implementar el acceso a datos en `TaskRepository`.
6. **API** — Agregar la acción en `TasksController` con sus atributos `[ProducesResponseType]`.
7. **Frontend Service** — Agregar el método en `task.service.ts`.
8. **Frontend Component** — Actualizar o crear el componente en `features/`.
9. **SQL** — Si hay cambio de esquema, crear `SQL/04_migration_nombre.sql`.
