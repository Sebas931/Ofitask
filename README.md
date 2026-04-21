# OfiTask — Gestión de Tareas Full Stack

Aplicación web completa para la gestión de tareas de equipos internos. Incluye tablero Kanban con drag-and-drop, dashboard con gráficas y API REST documentada con Swagger.

---

## Stack tecnológico

| Capa | Tecnología |
|---|---|
| Frontend | Angular 17 (Standalone Components) |
| Drag & Drop | Angular CDK |
| Gráficas | Chart.js 4 |
| Estilos | SCSS personalizado (OfiTaskPaleta) |
| Backend | ASP.NET Core Web API (.NET 8) |
| ORM | Entity Framework Core 8 |
| Base de datos | SQL Server 2022 (Docker) |
| Documentación API | Swagger / Swashbuckle |

---

## Funcionalidades

- **Tablero Kanban** — 3 columnas (Pendiente / En Progreso / Completada) con drag-and-drop entre columnas. El estado se actualiza automáticamente en la base de datos al soltar una tarjeta.
- **Filtros en tiempo real** — por responsable y rango de fecha estimada de cierre, sin recargar la página.
- **Crear y editar tareas** — formulario reactivo con validaciones. El mismo componente detecta si está en modo creación o edición según la URL.
- **Dashboard** — KPIs por estado, gráfico de línea con tendencia de creación de tareas (últimos 30 días) y gráfico doughnut de distribución por estado.
- **API REST** — documentada en Swagger con ejemplos de request/response para cada endpoint.

---

## Arquitectura

### Backend — 4 capas (Clean Architecture simplificada)

```
TaskManager.API            → Controllers, Middleware, DI (Program.cs)
       ↓ usa
TaskManager.Application    → DTOs, Interfaces (ITaskRepository, ITaskService), TaskService
       ↓ usa
TaskManager.Domain         → TaskItem (entidad), TaskItemStatus, TaskItemPriority (enums)
       ↑ implementado por
TaskManager.Infrastructure → AppDbContext (EF Core), TaskRepository
```

Las dependencias fluyen solo hacia adentro. Domain no conoce a nadie. Application no referencia EF Core. La capa API nunca expone entidades de dominio — solo DTOs.

### Frontend — Angular 17 Standalone

```
app.config.ts         → Providers globales (Router, HttpClient, Animations)
app.routes.ts         → Definición de rutas SPA
core/task.service.ts  → Único punto de acceso a la API REST
shared/models/        → Interfaces TypeScript (Task, SummaryDto, etc.)
features/
  ├── task-list/      → Tablero Kanban con CDK drag-drop
  ├── task-form/      → Crear y editar tareas (Reactive Forms)
  └── summary/        → Dashboard con Chart.js
```

---

## Estructura del proyecto

```
Ofitask/
├── Backend/
│   ├── docker-compose.yml
│   ├── TaskManager.sln
│   ├── SQL/
│   │   ├── 01_create_tables.sql
│   │   ├── 02_seed_data.sql
│   │   └── 03_views_and_procedures.sql
│   ├── TaskManager.Domain/
│   ├── TaskManager.Application/
│   ├── TaskManager.Infrastructure/
│   └── TaskManager.API/
│       ├── Controllers/TasksController.cs
│       ├── Middleware/ErrorHandlingMiddleware.cs
│       ├── Properties/launchSettings.json
│       └── Program.cs
├── Frontend/task-manager-frontend/
│   └── src/app/
│       ├── core/services/task.service.ts
│       ├── shared/models/
│       └── features/
│           ├── task-list/
│           ├── task-form/
│           └── summary/
├── DOCUMENTACION_TECNICA.md
└── README.md
```

---

## Requisitos previos

| Herramienta | Verificar con |
|---|---|
| Docker Desktop | `docker --version` |
| .NET 8 SDK | `dotnet --version` |
| Node.js 18+ | `node --version` |
| Angular CLI 17 | `ng version` |

Instalar Angular CLI si no está disponible:
```bash
npm install -g @angular/cli@17
```

---

## Configuración y ejecución

### 1. Base de datos — SQL Server en Docker

```bash
cd Backend
docker compose up -d
```

Esperar ~15 segundos y ejecutar los scripts en orden desde SSMS u otro cliente SQL:

```
Backend/SQL/01_create_tables.sql   → Crea la BD TaskManagerDB y la tabla Tareas
Backend/SQL/02_seed_data.sql       → Inserta 10 tareas de ejemplo (idempotente)
Backend/SQL/03_views_and_procedures.sql → Vista y stored procedure opcionales
```

**Connection string:**
```
Server=localhost,1433;Database=TaskManagerDB;User Id=sa;Password=TaskManager@2024;TrustServerCertificate=True;
```

### 2. API .NET

```bash
cd Backend/TaskManager.API
dotnet restore
dotnet run
```

| Servicio | URL |
|---|---|
| API REST | http://localhost:5000 |
| Swagger UI | http://localhost:5000/swagger |

### 3. Frontend Angular

```bash
cd Frontend/task-manager-frontend
npm install
ng serve
```

| Servicio | URL |
|---|---|
| Aplicación | http://localhost:4200 |

> La API debe estar corriendo antes de abrir la aplicación.

---

## API Reference

**Base URL:** `http://localhost:5000/api/tasks`  
Los enums se reciben y devuelven como **strings**.

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/tasks` | Listar tareas. Filtro opcional: `?estado=Pendiente` |
| `GET` | `/api/tasks/{id}` | Obtener tarea por Id |
| `GET` | `/api/tasks/summary` | Resumen para el Dashboard |
| `POST` | `/api/tasks` | Crear tarea |
| `PUT` | `/api/tasks/{id}` | Actualizar tarea completa |
| `PATCH` | `/api/tasks/{id}/status` | Cambiar solo el estado |

**Valores válidos:**
- `estado`: `Pendiente` | `EnProgreso` | `Completada`
- `prioridad`: `Baja` | `Media` | `Alta`

Ejemplo body `POST /api/tasks`:
```json
{
  "titulo": "Configurar servidor",
  "descripcion": "Instalar dependencias en producción",
  "estado": "Pendiente",
  "prioridad": "Alta",
  "responsable": "Juan Pérez",
  "fechaEstimadaCierre": "2025-06-30"
}
```

---

## Rutas del frontend

| Ruta | Descripción |
|---|---|
| `/tareas` | Tablero Kanban |
| `/tareas/nueva` | Crear tarea |
| `/tareas/:id/editar` | Editar tarea |
| `/resumen` | Dashboard |

---

## Decisiones técnicas destacadas

**`PATCH /status` separado del `PUT` completo**  
Mover una tarjeta en el Kanban no debería requerir enviar todos los campos. El endpoint ligero permite que el tablero haga un cambio de estado sin abrir el formulario.

**Actualización optimista en el Kanban**  
Al arrastrar una tarjeta, Angular la mueve visualmente de inmediato y luego llama a la API. Si la API falla, revierte la tarjeta a su columna original.

**Enums como `int` en BD, `string` en JSON**  
Se almacenan como enteros para eficiencia (`CHECK CONSTRAINTS` en SQL). EF Core los convierte automáticamente. El `JsonStringEnumConverter` global los serializa como texto en las respuestas.

**Filtros en memoria en el frontend**  
El tablero carga todas las tareas al iniciar (necesita las 3 columnas). Filtrar en el cliente es instantáneo y evita una llamada a la API por cada cambio de filtro.

**Soft delete con campo `Activa`**  
Las tareas nunca se eliminan físicamente. `Activa = false` las oculta de todos los listados normales.

**Paleta OfiTaskPaleta en variables CSS globales**  
Todos los colores se definen en `styles.scss` como custom properties (`:root`). Ningún componente hardcodea valores hexadecimales.

---

## Uso de Inteligencia Artificial

**Herramienta utilizada:** Claude Code (Anthropic)

**Partes donde se utilizó IA:**
- Generación del esqueleto completo de la solución (4 proyectos, estructura de carpetas, `.csproj`, `.sln`)
- Implementación inicial de entidades, DTOs, interfaces, servicio y repositorio
- Controllers con anotaciones de Swagger y middleware de manejo de errores global
- Scripts SQL (DDL, seed y vista/SP)
- Configuración de `Program.cs` (DI, CORS, Swagger, middleware)
- Scaffolding del frontend (servicio HTTP, componentes, templates, estilos globales)
- Tablero Kanban con Angular CDK drag-drop y actualización optimista
- Dashboard con Chart.js (gráfico de línea y doughnut)
- Documentación XML (C#) y JSDoc (TypeScript) en todos los archivos

**Qué se revisó y ajustó manualmente:**
- Coherencia entre enums del backend y strings del frontend
- Decisión de nombrar la entidad `TaskItem` para evitar conflicto con `System.Threading.Tasks.Task`
- Validación del flujo de dependencias entre capas
- Ajuste de la connection string para Docker (`localhost,1433`)
- Definición de la paleta OfiTaskPaleta con los colores del proyecto
- Lógica del ciclo de estados y representación visual en el Kanban
- Corrección de advertencias del compilador Angular

**Decisiones propias (no generadas por IA):**
- El nombre del producto: **OfiTask**
- La paleta de colores OfiTaskPaleta
- La arquitectura en capas sobre una solución más simple
- El endpoint `PATCH /status` separado del `PUT` completo
- La decisión de exponer enums como strings en la API
