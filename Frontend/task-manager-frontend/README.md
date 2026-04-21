# OfiTask – Frontend

Aplicación web de gestión de tareas desarrollada en Angular 17 con la paleta de colores **OfiTaskPaleta**.

## Stack tecnológico

| Capa | Tecnología |
|---|---|
| Framework | Angular 17 (standalone components) |
| Estilos | SCSS personalizado (OfiTaskPaleta) |
| Formularios | Reactive Forms |
| HTTP | HttpClient + `provideHttpClient()` |
| Routing | Angular Router |

---

## Requisitos previos

- Node.js 18+
- Angular CLI 17: `npm install -g @angular/cli@17`
- Backend API corriendo en `http://localhost:5000`

---

## Instrucciones de ejecución

```bash
npm install
ng serve
```

La aplicación queda en: **`http://localhost:4200`**

> Asegúrate de que la API del backend esté corriendo antes de abrir la app.

---

## Pantallas

| Ruta | Componente | Descripción |
|---|---|---|
| `/tareas` | TaskListComponent | Listado con filtros por estado y cambio rápido de estado |
| `/tareas/nueva` | TaskFormComponent | Formulario reactivo para crear tarea |
| `/tareas/:id/editar` | TaskFormComponent | Formulario pre-cargado para editar tarea |
| `/resumen` | SummaryComponent | Dashboard con métricas por estado y prioridad |

---

## Estructura de carpetas

```
src/
├── styles.scss                        ← OfiTaskPaleta + clases utilitarias globales
├── environments/environment.ts        ← apiUrl configurable
└── app/
    ├── app.component                  ← Navbar + router-outlet
    ├── app.config.ts                  ← provideRouter + provideHttpClient
    ├── app.routes.ts                  ← Definición de rutas
    ├── core/
    │   └── services/task.service.ts   ← Todos los métodos HTTP hacia la API
    ├── shared/
    │   └── models/
    │       ├── task.model.ts          ← Interfaces Task, CreateTaskDto, UpdateTaskDto
    │       └── summary.model.ts       ← Interface SummaryDto
    └── features/
        ├── task-list/                 ← HU-01: Listar | HU-02: Filtrar | HU-06: Cambiar estado
        ├── task-form/                 ← HU-04: Crear | HU-05: Editar
        └── summary/                   ← HU-07: Dashboard de métricas
```

---

## Paleta OfiTaskPaleta

| Variable CSS | Color | Uso |
|---|---|---|
| `--color-primario` | `#0090FF` | Botones principales, links, navbar activo |
| `--color-secundario` | `#1F4E79` | Navbar, títulos, encabezados de tabla |
| `--color-fondo` | `#EAF4FF` | Fondo general de la aplicación |
| `--color-texto` | `#374151` | Texto del cuerpo |
| `--color-exito` | `#10B981` | Badge "Completada", botón de avance final |
| `--color-advertencia` | `#F59E0B` | Badge "Pendiente", botón de avance inicial |
| `--color-blanco` | `#FFFFFF` | Cards, formularios, fondo de tabla |

---

## Decisiones técnicas

**Standalone components (Angular 17)**  
Enfoque moderno sin NgModules. Cada componente declara sus propios imports, reduciendo el acoplamiento y mejorando la legibilidad.

**Paleta en variables CSS globales**  
Los colores se definen como custom properties en `styles.scss` (`:root`). Todos los componentes los consumen sin duplicar valores.

**Cambio de estado cíclico desde el listado**  
El botón "▶ [siguiente estado]" avanza la tarea en el ciclo `Pendiente → En Progreso → Completada` con un solo clic vía `PATCH`. Evita abrir el formulario para una operación frecuente.

**Enums como strings**  
El backend serializa los enums como strings. El frontend los usa directamente sin mapeos numéricos.

**URL de la API en `environment.ts`**  
Centralizada. Para cambiar el servidor destino basta modificar `apiUrl` en un solo lugar.

---

## Uso de Inteligencia Artificial

**Herramienta utilizada:** Claude Code (Anthropic)

**Partes donde se utilizó IA:**
- Scaffolding del proyecto (`ng new`, `ng generate service/component`)
- Implementación inicial de modelos, servicio HTTP, componentes y templates
- Sistema de estilos global (SCSS con variables CSS y clases utilitarias)
- Routing y configuración de providers standalone

**Qué se revisó y ajustó manualmente:**
- Definición de la paleta **OfiTaskPaleta** con los colores exactos del proyecto
- Lógica del ciclo de estados y su representación visual en los botones del listado
- Corrección de advertencias del compilador Angular (optional chaining en `Record<string, T>`)
- Verificación de que los strings de enum coincidan con los que devuelve el backend

**Lo que NO generó la IA (decisiones propias):**
- El nombre del producto: **OfiTask**
- La paleta de colores OfiTaskPaleta
- La decisión de barras de progreso en el dashboard en lugar de gráficos
- La UX de cambio rápido de estado con un solo clic desde el listado
