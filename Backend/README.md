# OfiTask – Backend API

API REST desarrollada en .NET 8 para la gestión de tareas de equipos internos.

## Stack tecnológico

| Capa | Tecnología |
|---|---|
| Framework | .NET 8 / ASP.NET Core |
| ORM | Entity Framework Core 8 |
| Base de datos | SQL Server 2022 (Docker) |
| Documentación | Swagger / Swashbuckle 6.5 |
| Contenedor DB | Docker + docker-compose |

---

## Arquitectura

Solución en 4 proyectos siguiendo arquitectura en capas:

```
TaskManager.Domain          → Entidades y enums (sin dependencias externas)
TaskManager.Application     → Interfaces, DTOs, lógica de negocio (TaskService)
TaskManager.Infrastructure  → AppDbContext (EF Core), TaskRepository
TaskManager.API             → Controllers, Middleware, configuración DI
```

**Flujo de dependencias:**
```
API → Application → Domain
         ↑
  Infrastructure
```

La capa `Application` define `ITaskRepository`, la implementación vive en `Infrastructure`. De esta forma, el dominio y la lógica de negocio no dependen de EF Core.

---

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/tasks` | Listar tareas activas. Filtro opcional: `?estado=Pendiente` |
| GET | `/api/tasks/{id}` | Obtener tarea por Id |
| GET | `/api/tasks/summary` | Resumen: totales por estado y prioridad |
| POST | `/api/tasks` | Crear tarea |
| PUT | `/api/tasks/{id}` | Actualizar tarea completa |
| PATCH | `/api/tasks/{id}/status` | Cambiar solo el estado |

### Valores de enums (se envían y reciben como string)

**Estado:** `Pendiente` | `EnProgreso` | `Completada`  
**Prioridad:** `Baja` | `Media` | `Alta`

---

## Requisitos previos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)

---

## Instrucciones de ejecución

### 1. Levantar SQL Server con Docker

```bash
cd Backend
docker compose up -d
```

Esperar ~15 segundos y verificar:
```bash
docker logs taskmanager-sql --tail 10
# Debe mostrar: SQL Server is now ready for client connections
```

### 2. Ejecutar los scripts SQL (en orden)

```powershell
# Crear base de datos y tabla
docker cp "SQL\01_create_tables.sql" taskmanager-sql:/tmp/01.sql
docker exec taskmanager-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "TaskManager@2024" -No -i /tmp/01.sql

# Insertar datos de prueba
docker cp "SQL\02_seed_data.sql" taskmanager-sql:/tmp/02.sql
docker exec taskmanager-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "TaskManager@2024" -No -i /tmp/02.sql

# Crear vista y stored procedure
docker cp "SQL\03_views_and_procedures.sql" taskmanager-sql:/tmp/03.sql
docker exec taskmanager-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "TaskManager@2024" -No -i /tmp/03.sql
```

### 3. Levantar la API

```bash
cd TaskManager.API
dotnet restore
dotnet run
```

La API queda disponible en:
- **API:** `http://localhost:5000/api/tasks`
- **Swagger:** `http://localhost:5000/swagger`

---

## Estructura de carpetas

```
Backend/
├── docker-compose.yml
├── TaskManager.sln
├── SQL/
│   ├── 01_create_tables.sql
│   ├── 02_seed_data.sql
│   └── 03_views_and_procedures.sql
├── TaskManager.Domain/
│   ├── Entities/TaskItem.cs
│   └── Enums/TaskItemStatus.cs, TaskItemPriority.cs
├── TaskManager.Application/
│   ├── DTOs/               ← CreateTaskDto, UpdateTaskDto, TaskResponseDto, SummaryDto
│   ├── Interfaces/         ← ITaskRepository, ITaskService
│   └── Services/TaskService.cs
├── TaskManager.Infrastructure/
│   ├── Data/AppDbContext.cs
│   └── Repositories/TaskRepository.cs
└── TaskManager.API/
    ├── Controllers/TasksController.cs
    ├── Middleware/ErrorHandlingMiddleware.cs
    ├── appsettings.json
    └── Program.cs
```

---

## Decisiones técnicas

**Enums como `int` en base de datos**  
Se almacenan como enteros con `CHECK CONSTRAINTS` para garantizar integridad. EF Core los convierte automáticamente. En la API se serializan como strings (`JsonStringEnumConverter`) para mayor legibilidad en el frontend y Swagger.

**`PATCH /tasks/{id}/status` separado del `PUT`**  
Permite cambiar el estado de una tarea de forma atómica sin enviar todo el objeto. Refleja el caso de uso real: avanzar el estado desde el listado sin abrir el formulario completo.

**`ITaskRepository` en la capa Application**  
El servicio de aplicación depende de una abstracción, no de EF Core directamente. Esto permite testear `TaskService` con un repositorio mock sin necesidad de base de datos.

**Resumen por LINQ en memoria**  
El endpoint `/summary` agrupa por estado y prioridad en C# después de traer solo las tareas activas. Para el volumen esperado (gestión interna) es suficiente. La vista SQL (`vw_TareaResumen`) y el stored procedure (`sp_ObtenerResumen`) están disponibles para consultas directas en base de datos.

**CORS configurado para `localhost:4200`**  
Puerto por defecto de Angular CLI en desarrollo. En producción se debe ajustar a la URL real del frontend.

---

## Uso de Inteligencia Artificial

**Herramienta utilizada:** Claude Code (Anthropic)

**Partes donde se utilizó IA:**
- Generación del esqueleto completo de la solución (4 proyectos, estructura de carpetas, archivos `.csproj`, `.sln`)
- Implementación inicial de entidades, DTOs, interfaces, servicio y repositorio
- Controllers con anotaciones de Swagger y manejo de errores
- Script SQL (DDL, seed y vista/SP)
- Configuración de `Program.cs` (DI, CORS, Swagger, middleware)

**Qué se revisó y ajustó manualmente:**
- Verificación de la coherencia entre enums del backend y strings esperados por el frontend
- Decisión de nombrar la entidad `TaskItem` (no `Task`) para evitar conflicto con `System.Threading.Tasks.Task`
- Validación de que el flujo de dependencias entre capas sea correcto (Domain no depende de nada externo)
- Ajuste de la connection string para Docker (`localhost,1433` con usuario `sa`)
- Revisión del modelo de datos contra los requerimientos funcionales del enunciado

**Lo que NO generó la IA (decisiones propias):**
- La elección de arquitectura en capas sobre una solución más simple (justificado por evaluación de arquitectura 25%)
- La decisión de exponer enums como strings en la API para facilitar el consumo desde Angular
- El endpoint `PATCH /status` separado del `PUT` completo
